<!DOCTYPE html>
<html lang="sr">
<head>
  <meta charset="UTF-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>AutoFokus — Pametni kalkulator kupovine i troškova vozila</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
  <link rel="stylesheet" href="style.css" />
</head>
<body>
  <!-- NAVIGACIJA -->
  <nav class="navbar">
    <div class="container nav-inner">
      <a href="#" class="logo">
        <span class="logo-icon">AF</span>
        <span>Auto<strong>Fokus</strong></span>
      </a>
      <div class="nav-links">
        <a href="#modeli">Izaberi klasu</a>
        <a href="#kalkulator">Kalkulator</a>
        <a href="#saveti">Analiza troška</a>
      </div>
      <a href="#kalkulator" class="nav-cta">Izračunaj odmah</a>
    </div>
  </nav>

  <!-- HERO SEKCIJA SA SLIKOM -->
  <header class="hero">
    <div class="hero-overlay"></div>
    <div class="container hero-content">
      <div class="hero-text">
        <span class="hero-tag">100% BESPLATAN ALAT ZA KUPCE VOZILA</span>
        <h1>Ne kupuj auto na slepo. Saznaj <span>pravu cenu</span> vožnje.</h1>
        <p>
          Cena na oglasu je samo prvi korak. Izaberi klasu vozila ili unesi svoje brojeve i odmah vidi koliko te auto stvarno košta svakog meseca.
        </p>
        <div class="hero-actions">
          <a href="#kalkulator" class="btn-primary">Pokreni kalkulator</a>
          <a href="#modeli" class="btn-secondary">Pogledaj primere vozila</a>
        </div>
      </div>

      <div class="hero-preview-card">
        <img
          src="https://images.unsplash.com/photo-1503376780353-7e6692767b70?auto=format&fit=crop&w=900&q=80"
          alt="Moderan automobil na putu"
        />
        <div class="hero-card-badge">
          <div>
            <small>Prosečan skriveni trošak</small>
            <strong>+180 € do 350 € / mes</strong>
          </div>
          <span class="pill-orange">Gorivo + Servis + Pad cene</span>
        </div>
      </div>
    </div>
  </header>

  <!-- SEKCIJA 1: VIZUELNE KARTICE VOZILA -->
  <section id="modeli" class="models-section">
    <div class="container">
      <div class="section-heading">
        <span class="section-kicker">KORAK 1 · BRZI IZBOR</span>
        <h2>Izaberi tip automobila koji gledaš</h2>
        <p>Klikni na jednu od kartica ispod da automatski popuniš realne troškove za tu klasu vozila.</p>
      </div>

      <div class="models-grid">
        <article class="model-card active" data-preset="gradski">
          <div class="model-img-wrap">
            <img
              src="https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?auto=format&fit=crop&w=700&q=80"
              alt="Gradski benzinac"
            />
            <span class="model-price-tag">~ 5.500 €</span>
          </div>
          <div class="model-body">
            <h3>Gradski benzinac</h3>
            <p>Idealno za grad i kraće relacije. Niža cena registracije i servisa.</p>
            <div class="model-specs">
              <span>7.4 l/100km</span>
              <span>12.000 km/god</span>
            </div>
          </div>
        </article>

        <article class="model-card" data-preset="dizel">
          <div class="model-img-wrap">
            <img
              src="https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=700&q=80"
              alt="Porodični dizel"
            />
            <span class="model-price-tag">~ 9.500 €</span>
          </div>
          <div class="model-body">
            <h3>Porodični dizel</h3>
            <p>Za duža putovanja i veću kilometražu. Mala potrošnja, skuplji servisi.</p>
            <div class="model-specs">
              <span>5.6 l/100km</span>
              <span>22.000 km/god</span>
            </div>
          </div>
        </article>

        <article class="model-card" data-preset="hibrid">
          <div class="model-img-wrap">
            <img
              src="https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=700&q=80"
              alt="Moderni hibrid"
            />
            <span class="model-price-tag">~ 16.500 €</span>
          </div>
          <div class="model-body">
            <h3>Noviji hibrid / SUV</h3>
            <p>Niska potrošnja u gradu i pouzdanost, ali veći godišnji gubitak vrednosti.</p>
            <div class="model-specs">
              <span>4.5 l/100km</span>
              <span>18.000 km/god</span>
            </div>
          </div>
        </article>

        <article class="model-card" data-preset="jeftin">
          <div class="model-img-wrap">
            <img
              src="https://images.unsplash.com/photo-1494976388531-d1058494cdd8?auto=format&fit=crop&w=700&q=80"
              alt="Prvi auto"
            />
            <span class="model-price-tag">~ 2.800 €</span>
          </div>
          <div class="model-body">
            <h3>Prvi auto (budžet)</h3>
            <p>Mali pad vrednosti i jeftina nabavka, ali treba računati na redovne popravke.</p>
            <div class="model-specs">
              <span>7.8 l/100km</span>
              <span>10.000 km/god</span>
            </div>
          </div>
        </article>
      </div>
    </div>
  </section>

  <!-- SEKCIJA 2: KALKULATOR -->
  <section id="kalkulator" class="calc-section">
    <div class="container">
      <div class="section-heading">
        <span class="section-kicker">KORAK 2 · PRILAGODI BROJEVE</span>
        <h2>Interaktivni kalkulator troškova</h2>
        <p>Pomeri klizač ili upiši tačne podatke za auto koji planiraš da kupiš.</p>
      </div>

      <div class="calc-layout">
        <!-- LEVI PANEL: UNOS -->
        <div class="panel input-panel">
          <div class="slider-card">
            <div class="slider-header">
              <label for="kilometraza">Koliko prelaziš godišnje?</label>
              <span class="km-badge"><strong id="kmPrikaz">12.000</strong> km</span>
            </div>
            <input type="range" id="kilometraza" min="2000" max="50000" step="500" value="12000" />
            <div class="slider-labels">
              <span>2.000 km (vikend vozač)</span>
              <span>25.000 km</span>
              <span>50.000 km (stalno na putu)</span>
            </div>
          </div>

          <div class="inputs-grid">
            <div class="input-group">
              <label for="cenaVozila">Cena vozila (€)</label>
              <input type="number" id="cenaVozila" value="5500" min="0" step="100" />
              <small>Cena iz oglasa</small>
            </div>

            <div class="input-group">
              <label for="prenosIPrviServis">Prenos + prvi servis (€)</label>
              <input type="number" id="prenosIPrviServis" value="550" min="0" step="20" />
              <small>Porez, tablice, veliki/mali servis</small>
            </div>

            <div class="input-group">
              <label for="potrosnja">Potrošnja (l / 100 km)</label>
              <input type="number" id="potrosnja" value="7.4" min="0" step="0.1" />
              <small>Prosečna kombinovana potrošnja</small>
            </div>

            <div class="input-group">
              <label for="cenaGoriva">Cena goriva (€ / l)</label>
              <input type="number" id="cenaGoriva" value="1.62" min="0" step="0.01" />
              <small>Trenutna cena litra goriva</small>
            </div>

            <div class="input-group">
              <label for="registracija">Registracija + polisa (€/god)</label>
              <input type="number" id="registracija" value="290" min="0" step="10" />
              <small>Tehnički pregled i osiguranje</small>
            </div>

            <div class="input-group">
              <label for="odrzavanje">Održavanje i gume (€/god)</label>
              <input type="number" id="odrzavanje" value="380" min="0" step="20" />
              <small>Mali servisi, kočnice, gume</small>
            </div>
          </div>

          <div class="input-group full-span">
            <label for="amortizacija">Godišnji pad vrednosti vozila (%)</label>
            <input type="number" id="amortizacija" value="7" min="0" max="50" step="0.5" />
            <small>Koliko auto realno gubi na vrednosti svake godine (prosek 6–10%)</small>
          </div>
        </div>

        <!-- DESNI PANEL: VIZUELNI REZULTATI -->
        <div class="panel output-panel">
          <div class="total-banner">
            <div>
              <span class="total-label">REALAN MESEČNI TROŠAK</span>
              <div class="total-number" id="mesecniTrosak">0 €</div>
              <span class="total-sub" id="godisnjiTrosak">0 € godišnje</span>
            </div>
            <button type="button" id="copyBtn" class="btn-copy">Kopiraj računicu</button>
          </div>

          <!-- KRUŽNI GRAFIKON + LEGENDA -->
          <div class="chart-box">
            <div class="donut-chart" id="donutChart">
              <div class="donut-hole">
                <strong id="cenaPoKm">0.00 €</strong>
                <span>po km</span>
              </div>
            </div>

            <div class="chart-legend">
              <div class="leg-row">
                <span class="leg-color c-blue"></span>
                <div class="leg-text">
                  <span>Gorivo</span>
                  <strong><span id="mesGorivo">0 €</span>/mes · <span id="procGorivo">0%</span></strong>
                </div>
              </div>

              <div class="leg-row">
                <span class="leg-color c-green"></span>
                <div class="leg-text">
                  <span>Registracija i servisi</span>
                  <strong><span id="mesRegOdrz">0 €</span>/mes · <span id="procRegOdrz">0%</span></strong>
                </div>
              </div>

              <div class="leg-row">
                <span class="leg-color c-orange"></span>
                <div class="leg-text">
                  <span>Pad vrednosti auta</span>
                  <strong><span id="mesPad">0 €</span>/mes · <span id="procPad">0%</span></strong>
                </div>
              </div>
            </div>
          </div>

          <!-- PROJEKCIJE -->
          <div class="kpi-strip">
            <div class="kpi-box">
              <span>Potrebno prvog dana</span>
              <strong id="trosakPrvogDana">0 €</strong>
            </div>
            <div class="kpi-box">
              <span>Ukupno za 3 godine</span>
              <strong id="trosak3God">0 €</strong>
            </div>
            <div class="kpi-box">
              <span>Ukupno za 5 godina</span>
              <strong id="trosak5God">0 €</strong>
            </div>
          </div>
        </div>
      </div>
    </div>
  </section>

  <!-- SEKCIJA 3: PAMETNA ANALIZA -->
  <section id="saveti" class="advisor-section">
    <div class="container">
      <div class="section-heading">
        <span class="section-kicker">KORAK 3 · ZAKLJUČAK</span>
        <h2>Šta ovi brojevi znače za tvoj džep?</h2>
      </div>
      <div class="advice-grid" id="savetiLista"></div>
    </div>
  </section>

  <!-- FOOTER -->
  <footer class="footer">
    <div class="container footer-inner">
      <div>
        <strong>AutoFokus</strong> — Besplatan kalkulator realnih troškova vozila.
      </div>
      <small>Svi proračuni su informativni i pomažu ti da doneseš pametniju odluku pre kupovine.</small>
    </div>
  </footer>

  <script src="script.js"></script>
</body>
</html>