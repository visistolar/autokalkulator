const presets = {
  gradski: {
    cenaVozila: 5500,
    prenosIPrviServis: 550,
    registracija: 290,
    kilometraza: 12000,
    potrosnja: 7.4,
    cenaGoriva: 1.62,
    odrzavanje: 380,
    amortizacija: 7
  },
  dizel: {
    cenaVozila: 9500,
    prenosIPrviServis: 750,
    registracija: 360,
    kilometraza: 22000,
    potrosnja: 5.6,
    cenaGoriva: 1.72,
    odrzavanje: 520,
    amortizacija: 8
  },
  hibrid: {
    cenaVozila: 16500,
    prenosIPrviServis: 650,
    registracija: 330,
    kilometraza: 18000,
    potrosnja: 4.5,
    cenaGoriva: 1.62,
    odrzavanje: 350,
    amortizacija: 9
  },
  jeftin: {
    cenaVozila: 2800,
    prenosIPrviServis: 450,
    registracija: 260,
    kilometraza: 10000,
    potrosnja: 7.8,
    cenaGoriva: 1.62,
    odrzavanje: 450,
    amortizacija: 5
  }
};

const ids = [
  "cenaVozila",
  "prenosIPrviServis",
  "registracija",
  "kilometraza",
  "potrosnja",
  "cenaGoriva",
  "odrzavanje",
  "amortizacija"
];

const els = Object.fromEntries(ids.map((id) => [id, document.getElementById(id)]));

const out = {
  kmPrikaz: document.getElementById("kmPrikaz"),
  mesecniTrosak: document.getElementById("mesecniTrosak"),
  trosakPrvogDana: document.getElementById("trosakPrvogDana"),
  godisnjiTrosak: document.getElementById("godisnjiTrosak"),
  cenaPoKm: document.getElementById("cenaPoKm"),
  trosak3God: document.getElementById("trosak3God"),
  trosak5God: document.getElementById("trosak5God"),
  donutChart: document.getElementById("donutChart"),
  procGorivo: document.getElementById("procGorivo"),
  procRegOdrz: document.getElementById("procRegOdrz"),
  procPad: document.getElementById("procPad"),
  mesGorivo: document.getElementById("mesGorivo"),
  mesRegOdrz: document.getElementById("mesRegOdrz"),
  mesPad: document.getElementById("mesPad"),
  savetiLista: document.getElementById("savetiLista"),
  copyBtn: document.getElementById("copyBtn")
};

let poslednjiRezime = "";

function num(input) {
  const val = parseFloat(input.value);
  return Number.isFinite(val) && val > 0 ? val : 0;
}

function formatEur(val) {
  return `${Math.round(val).toLocaleString("sr-RS")} €`;
}

function generisiSavete(data) {
  const kartice = [];

  if (data.pGorivo > 48) {
    kartice.push({
      tip: "warn",
      naslov: "Gorivo je najveći trošak",
      tekst: `Čak ${Math.round(data.pGorivo)}% tvog budžeta (${formatEur(data.mesGorivo)} mesečno) odlazi na pumpu. Na ovu kilometražu razmisli o štedljivijem dizelu, hibridu ili TNG instalaciji.`
    });
  } else if (data.kilometraza < 8000 && data.mesecniTrosak > 180) {
    kartice.push({
      tip: "warn",
      naslov: "Visoka cena po kilometru",
      tekst: `Pošto godišnje prelaziš samo ${data.kilometraza.toLocaleString("sr-RS")} km, svaki kilometar te košta ${data.cenaPoKm.toFixed(2)} €. Za kratke relacije taksi ili car-sharing mogu biti povoljniji.`
    });
  } else {
    kartice.push({
      tip: "good",
      naslov: "Dobar balans vožnje i troškova",
      tekst: `Godišnja kilometraža lepo opravdava fiksne troškove registracije i održavanja — auto koristiš optimalno.`
    });
  }

  if (data.cenaVozila > 0 && data.prenosIPrviServis / data.cenaVozila < 0.06) {
    kartice.push({
      tip: "warn",
      naslov: "Mala rezerva za prvi dan",
      tekst: `Iznos od ${formatEur(data.prenosIPrviServis)} je tesan za prenos i veliki servis. Preporuka je da uvek ostaviš bar 8–10% cene auta sa strane.`
    });
  } else {
    kartice.push({
      tip: "good",
      naslov: "Siguran budžet za start",
      tekst: `Odvojio si realnu rezervu (${formatEur(data.prenosIPrviServis)} povrh cene auta) za porez, tablice i prvi servis odmah po kupovini.`
    });
  }

  const taksiVoznji = Math.round(data.mesecniTrosak / 5);
  kartice.push({
    tip: "info",
    naslov: "Poređenje sa taksijem",
    tekst: `Mesečni trošak ovog auta (${formatEur(data.mesecniTrosak)}) jednak je ceni od oko ${taksiVoznji} prosečnih gradskih vožnji taksijem svakog meseca.`
  });

  out.savetiLista.innerHTML = kartice
    .map(
      (k) => `
      <article class="advice-card ${k.tip === "warn" ? "warn" : k.tip === "good" ? "good" : ""}">
        <h3>${k.naslov}</h3>
        <p>${k.tekst}</p>
      </article>`
    )
    .join("");
}

function izracunaj() {
  const cenaVozila = num(els.cenaVozila);
  const prenosIPrviServis = num(els.prenosIPrviServis);
  const registracija = num(els.registracija);
  const kilometraza = num(els.kilometraza);
  const potrosnja = num(els.potrosnja);
  const cenaGoriva = num(els.cenaGoriva);
  const odrzavanje = num(els.odrzavanje);
  const amortizacija = num(els.amortizacija);

  out.kmPrikaz.textContent = kilometraza.toLocaleString("sr-RS");

  const trosakPrvogDana = cenaVozila + prenosIPrviServis;
  const godisnjeGorivo = (kilometraza / 100) * potrosnja * cenaGoriva;
  const godisnjeRegOdrz = registracija + odrzavanje;
  const godisnjiPad = cenaVozila * (amortizacija / 100);

  const godisnjiTrosak = godisnjeGorivo + godisnjeRegOdrz + godisnjiPad;
  const mesecniTrosak = godisnjiTrosak / 12;
  const cenaPoKm = kilometraza > 0 ? godisnjiTrosak / kilometraza : 0;

  const trosak3God = prenosIPrviServis + godisnjiTrosak * 3;
  const trosak5God = prenosIPrviServis + godisnjiTrosak * 5;

  out.trosakPrvogDana.textContent = formatEur(trosakPrvogDana);
  out.godisnjiTrosak.textContent = `${formatEur(godisnjiTrosak)} godišnje`;
  out.mesecniTrosak.textContent = formatEur(mesecniTrosak);
  out.cenaPoKm.textContent = `${cenaPoKm.toFixed(2)} €`;
  out.trosak3God.textContent = formatEur(trosak3God);
  out.trosak5God.textContent = formatEur(trosak5God);

  const mesGorivo = godisnjeGorivo / 12;
  const mesRegOdrz = godisnjeRegOdrz / 12;
  const mesPad = godisnjiPad / 12;

  out.mesGorivo.textContent = formatEur(mesGorivo);
  out.mesRegOdrz.textContent = formatEur(mesRegOdrz);
  out.mesPad.textContent = formatEur(mesPad);

  const ukupnoMes = mesGorivo + mesRegOdrz + mesPad;
  const pGorivo = ukupnoMes > 0 ? (mesGorivo / ukupnoMes) * 100 : 0;
  const pRegOdrz = ukupnoMes > 0 ? (mesRegOdrz / ukupnoMes) * 100 : 0;
  const pPad = ukupnoMes > 0 ? (mesPad / ukupnoMes) * 100 : 0;

  out.procGorivo.textContent = `${Math.round(pGorivo)}%`;
  out.procRegOdrz.textContent = `${Math.round(pRegOdrz)}%`;
  out.procPad.textContent = `${Math.round(pPad)}%`;

  const krajPlave = pGorivo;
  const krajZelene = pGorivo + pRegOdrz;
  out.donutChart.style.background = `conic-gradient(
    #3b82f6 0% ${krajPlave}%,
    #10b981 ${krajPlave}% ${krajZelene}%,
    #f97316 ${krajZelene}% 100%
  )`;

  generisiSavete({
    cenaVozila,
    prenosIPrviServis,
    kilometraza,
    mesecniTrosak,
    cenaPoKm,
    mesGorivo,
    pGorivo
  });

  poslednjiRezime = `AutoFokus računica (auto ${formatEur(cenaVozila)}, ${kilometraza.toLocaleString("sr-RS")} km/god):
- Potrebno prvog dana: ${formatEur(trosakPrvogDana)}
- Realan mesečni trošak: ${formatEur(mesecniTrosak)}
- Cena po km: ${cenaPoKm.toFixed(2)} €
- Ukupan trošak za 5 god: ${formatEur(trosak5God)}`;
}

document.querySelectorAll(".model-card").forEach((card) => {
  card.addEventListener("click", () => {
    document.querySelectorAll(".model-card").forEach((c) => c.classList.remove("active"));
    card.classList.add("active");
    const data = presets[card.dataset.preset];
    Object.entries(data).forEach(([key, val]) => {
      els[key].value = val;
    });
    izracunaj();
  });
});

ids.forEach((id) => {
  els[id].addEventListener("input", () => {
    document.querySelectorAll(".model-card").forEach((c) => c.classList.remove("active"));
    izracunaj();
  });
});

out.copyBtn.addEventListener("click", async () => {
  try {
    await navigator.clipboard.writeText(poslednjiRezime);
    const stariTekst = out.copyBtn.textContent;
    out.copyBtn.textContent = "Kopirano!";
    setTimeout(() => {
      out.copyBtn.textContent = stariTekst;
    }, 1800);
  } catch {
    alert(poslednjiRezime);
  }
});

izracunaj();