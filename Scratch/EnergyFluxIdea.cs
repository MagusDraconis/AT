// EnergyFluxIdea.cs  —  a simple quantitative probe of the idea:
//
//   "Gravity is a by-product of a quantized radial energy flux (0..100 %, straight out from a centre),
//    and the one-way speed of light is direction-dependent because of that flux."
//
// Only STANDARD physics is used, no fitted parameters and no new fields:
//   - the Newtonian limit of GR: the active (Tolman) mass density is u + sum(p_i) (c = 1),
//   - the photon picture of an energy flux,
//   - the Reichenbach synchronization parameter (what "one-way speed" means),
//   - Michelson-Morley-type round-trip anisotropy and its modern bound,
//   - the Bernoulli analogy (fluid between plates) and its vacuum counterpart (radiation pressure, Casimir).
//
// Run:   dotnet run Scratch/EnergyFluxIdea.cs
// (a .NET 10/11 file-based app: no project file, nothing else in the repository is touched)

using System.Globalization;

var inv = CultureInfo.InvariantCulture;

// ---- physical constants (SI, CODATA / IAU) ----------------------------------------------------------
const double c = 299_792_458.0;            // m / s
const double G = 6.67430e-11;              // m^3 kg^-1 s^-2
const double h = 6.62607015e-34;           // J s
const double hbar = 1.054571817e-34;       // J s
const double Msun = 1.98847e30;            // kg
const double Lsun = 3.828e26;              // W  (solar luminosity)
const double Rsun = 6.957e8;               // m
const double AU = 1.495978707e11;          // m
const double yr = 3.15576e7;               // s

void Section(string s)
{
    Console.WriteLine();
    Console.WriteLine("======================================================================");
    Console.WriteLine(s);
    Console.WriteLine("======================================================================");
}

string E(double v, int p = 3) => v.ToString("E" + p, inv);
string F(double v, int p = 3) => v.ToString("F" + p, inv);

// =====================================================================================================
// 1. DOES AN ENERGY FLUX GRAVITATE?  (the part of the idea that is TRUE in GR)
// =====================================================================================================
Section("1. Does an energy flux gravitate?  Newtonian limit of GR: active mass density = (u + sum p_i) / c^2");

// Work in units where the energy density u is 1 (so the answer is "times u / c^2").
// For a fluid / beam the pressure is a tensor: p_x, p_y, p_z are its principal pressures.
double dust = (1.0) / 1.0;                          // u only, no pressure
double beamX = (1.0 + 1.0);                         // u + p_x = u + u = 2u  (null dust along x)
double beamY = (1.0 + 1.0);                         // same for any direction: the sum is direction-independent
double isotropic = (1.0 + 3.0 * (1.0 / 3.0));       // radiation gas: p = u/3 in each of three axes -> 2u

Console.WriteLine($"  dust (rest mass, no pressure)            active mass = {F(dust, 3)} x (u/c^2)");
Console.WriteLine($"  collimated light beam along x            active mass = {F(beamX, 3)} x (u/c^2)  [u + p_x, p_x = u]");
Console.WriteLine($"  collimated light beam along y or z       active mass = {F(beamY, 3)} x (u/c^2)  [same sum, any direction]");
Console.WriteLine($"  isotropic radiation (p = u/3 per axis)   active mass = {F(isotropic, 3)} x (u/c^2)  [u + 3*(u/3)]");
Console.WriteLine();
Console.WriteLine("  => A flux DOES gravitate - twice per unit energy density compared with cold rest mass -");
Console.WriteLine("     but the strength is the SAME for every beam direction. Direction does not enter.");
Console.WriteLine("     (This is the standard active/Tolman mass; the exact GR solution for a radial radiation");
Console.WriteLine("      outflow is the Vaidya metric, which is spherically symmetric.)");

// =====================================================================================================
// 2. THE RADIAL FLUX FROM A SOURCE: how much gravity can it actually produce?
// =====================================================================================================
Section("2. A steady radial flux from a centre: it must be powered, and how much does it gravitate?");

double mdot = Lsun / (c * c);                       // kg / s lost by the source
Console.WriteLine($"  A steady radial flux of luminosity L needs the source to lose mass at Mdot = L / c^2");
Console.WriteLine($"  Sun: L = {E(Lsun)} W  ->  Mdot = {E(mdot)} kg/s");
Console.WriteLine($"       per year       = {E(mdot * yr)} kg/yr");
Console.WriteLine($"       over 4.6 Gyr   = {E(mdot * yr * 4.6e9 / Msun)} of M_sun  ({F(mdot * yr * 4.6e9 / Msun * 100, 4)} %)");
Console.WriteLine();

double S = Lsun / (4.0 * Math.PI * AU * AU);        // W / m^2 at 1 AU
double u = S / c;                                   // J / m^3 energy density of the sunlight
double rhoActive = 2.0 * u / (c * c);               // kg / m^3 active mass density of the beam
Console.WriteLine($"  At 1 AU: flux density S = {F(S, 2)} W/m^2  (the measured solar constant)");
Console.WriteLine($"           energy density u = S / c = {E(u)} J/m^3");
Console.WriteLine($"           active mass density 2u/c^2 = {E(rhoActive)} kg/m^3");
Console.WriteLine();

// Active mass of the steady flux between the Sun's surface and 1 AU:
//   2 * integral(u/c^2) 4 pi r^2 dr  =  2 * L * dR / c^3
double Mflux = 2.0 * Lsun * (AU - Rsun) / (c * c * c);
double gSun = G * Msun / (AU * AU);
Console.WriteLine($"  Active gravitational mass of the whole flux between the Sun and 1 AU:");
Console.WriteLine($"      M_flux = 2 L (1 AU - R_sun) / c^3 = {E(Mflux)} kg");
Console.WriteLine($"      fraction of M_sun                 = {E(Mflux / Msun)}");
Console.WriteLine($"      the Sun's acceleration at 1 AU: G M_sun / AU^2 = {F(gSun, 6)} m/s^2;");
Console.WriteLine($"      the flux's share of it: {E(gSun * Mflux / Msun)} m/s^2");
Console.WriteLine();
Console.WriteLine("  => The flux gravitates, but the Sun's gravity is the rest mass: the flux adds 1e-18.");
Console.WriteLine("     To make gravity the product of a flux the source would have to radiate away its own mass.");

// =====================================================================================================
// 3. QUANTIZATION: "energy can only move or not, between 0 and 100 %"
// =====================================================================================================
Section("3. Quantization of the flux: photons set the step; the 0..100 % fraction is continuous");

double lambda = 500e-9;                             // 500 nm (green light)
double Egamma = h * c / lambda;
double photonsPerWatt = 1.0 / Egamma;
Console.WriteLine($"  photon at {F(lambda * 1e9, 0)} nm: E_gamma = h c / lambda = {E(Egamma)} J");
Console.WriteLine($"  a 1 W beam: {E(photonsPerWatt)} photons/s  ->  smallest step in the flux fraction = 1/N = {E(1.0 / photonsPerWatt)}");
Console.WriteLine($"  the Sun at 500 nm: {E(Lsun / Egamma)} photons/s;");
Console.WriteLine($"  active mass of ONE photon: E_gamma/c^2 = {E(Egamma / (c * c))} kg");
Console.WriteLine();
Console.WriteLine("  => Energy flux IS quantized (integer photon number) - that is standard QM.");
Console.WriteLine("     But there is no law quantizing the FRACTION between 0 and 100 %: for any beam the");
Console.WriteLine("     step is 1/N, which is ~1e-18 for 1 W of visible light. The 0..100 % is a unit choice.");

// =====================================================================================================
// 4. ONE-WAY AND TWO-WAY LIGHT SPEED
// =====================================================================================================
Section("4. The speed of light: what 'one-way' means and what the round trip measures");

// Reichenbach synchronization:  t_eps = t + (2 eps - 1) x / c ,  eps in [0, 1].
// The one-way speeds become c_+ = c/(2 eps) and c_- = c/(2(1-eps)); the round trip is 2L/c for every eps.
double L = 1000.0;                                  // 1 km arm
Console.WriteLine($"  Reichenbach synchronization t_eps = t + (2 eps - 1) x / c,   arm L = {F(L, 0)} m");
Console.WriteLine("     eps     c_forward/c    c_backward/c    t_forward (us)   t_backward (us)   round trip (us)");
foreach (double eps in new[] { 0.10, 0.25, 0.50, 0.75, 0.90 })
{
    double cPlus = c / (2.0 * eps);
    double cMinus = c / (2.0 * (1.0 - eps));
    double tPlus = L / cPlus;
    double tMinus = L / cMinus;
    Console.WriteLine($"    {F(eps, 2)}       {F(cPlus / c, 4),10}       {F(cMinus / c, 4),10}        {F(tPlus * 1e6, 6),10}       {F(tMinus * 1e6, 6),10}      {F((tPlus + tMinus) * 1e6, 6),10}");
}
double rt0 = 2.0 * L / c;
double rtShift = Math.Abs((L / (c / (2.0 * 0.10)) + L / (c / (2.0 * 0.90))) - rt0);
Console.WriteLine($"  round trip is independent of eps: variation {E(rtShift)} s  (= {E(rtShift / rt0)} relative)");
Console.WriteLine();
Console.WriteLine("  => The one-way speed is a SYNCHRONIZATION CHOICE (Reichenbach), not a measurable number:");
Console.WriteLine("     for any eps the two one-way speeds differ and the round trip is the same.");
Console.WriteLine();

// What a REAL preferred frame would do: it would show up in the round trip.
// Along the preferred direction: t = 2L / (c (1 - beta^2));  perpendicular: t = 2L / (c sqrt(1 - beta^2)).
Console.WriteLine("  A real preferred frame (aether) WOULD show up in the round trip:");
Console.WriteLine("     beta        t_parallel - t_perp over t     (fractional anisotropy)");
foreach (double beta in new[] { 1e-5, 1e-6, 1e-8, 1e-9 })
{
    // 1/sqrt(1-x) - 1 written as x / (sqrt(1-x) (1 + sqrt(1-x))) so that tiny beta does not cancel
    double x = beta * beta;
    double root = Math.Sqrt(1.0 - x);
    double aniso = x / (root * (1.0 + root));
    Console.WriteLine($"    {E(beta, 1)}       {E(aniso)}");
}
Console.WriteLine("  modern round-trip bounds (Michelson-Morley type, resonant cavities): delta c / c < 1e-17");
Console.WriteLine("  (Herrmann et al. 2009; Eisele et al. 2009; Nagel et al. 2015 reach 1e-18)");
Console.WriteLine();
Console.WriteLine("  => A one-way anisotropy with an isotropic round trip is not a physical effect - it is a");
Console.WriteLine("     coordinate convention. Any physical directional effect has to survive in the round trip,");
Console.WriteLine("     and none is seen at the 1e-17 level. A radial flux is spherically symmetric, so it cannot");
Console.WriteLine("     single out a direction in the first place.");

// =====================================================================================================
// 5. THE AIR-BETWEEN-PLATES ANALOGY
// =====================================================================================================
Section("5. The analogy: air between close plates, and what the vacuum has instead");

double rhoAir = 1.2;                                // kg / m^3
double vAir = 10.0;                                 // m / s between the plates
double dp = 0.5 * rhoAir * vAir * vAir;             // Bernoulli pressure drop
double area = 0.1 * 0.1;                            // 10 cm x 10 cm plate
Console.WriteLine($"  air: v = {F(vAir, 0)} m/s between the plates -> delta p = 0.5 rho v^2 = {F(dp, 1)} Pa");
Console.WriteLine($"  force on a {F(area * 1e4, 0)} cm^2 plate: F = dp * A = {F(dp * area, 2)} N  (pulls the plates together)");
Console.WriteLine("  This needs: (a) a fluid, (b) a reservoir at the higher static pressure outside the gap.");
Console.WriteLine();
double pRad = S / c;                                // radiation pressure of sunlight (absorbed)
Console.WriteLine($"  Vacuum with a radiation flux instead: pressure = S/c = {E(pRad)} Pa at 1 AU");
Console.WriteLine($"  A beam has p = u (positive), an isotropic gas p = u/3 (positive): radiation PRESSURE PUSHES OUT.");
Console.WriteLine("  There is no negative pressure from a flow in vacuum: the stress-energy has the same sign.");
Console.WriteLine();
// The one real vacuum case of plates pulled together: the Casimir effect.
double dCas = 1e-6;                                 // 1 micron gap
double pCas = Math.PI * Math.PI * hbar * c / (240.0 * Math.Pow(dCas, 4));
Console.WriteLine($"  The real 'vacuum pulls plates together' effect is the Casimir force:");
Console.WriteLine($"     F/A = pi^2 hbar c / (240 d^4) = {E(pCas)} Pa at d = 1 um  (attractive)");
Console.WriteLine("     It comes from the restricted vacuum mode spectrum, not from an energy flux.");

// =====================================================================================================
// 6. SUMMARY
// =====================================================================================================
Section("6. Summary: what the numbers say about the four parts of the idea");
Console.WriteLine("  A. 'Gravity is a by-product of energy flux'");
Console.WriteLine("     - TRUE but small: flux gravitates 2x per unit energy density (u + sum p_i),");
Console.WriteLine("       direction-independently; for the Sun the flux contributes ~1e-18 of the gravity.");
Console.WriteLine("     - A steady radial flux requires mass loss Mdot = L/c^2 (Sun: 4.3e9 kg/s, 0.03 % over 4.6 Gyr).");
Console.WriteLine();
Console.WriteLine("  B. 'Energy flux is quantized, between 0 and 100 %'");
Console.WriteLine("     - The flux is quantized (photons); the 0..100 % fraction is not a law: step = 1/N ~ 1e-18 at 1 W.");
Console.WriteLine();
Console.WriteLine("  C. 'The flux goes straight out from a centre'");
Console.WriteLine("     - A steady radial flux is spherically symmetric (Vaidya): it has no direction to pick.");
Console.WriteLine();
Console.WriteLine("  D. 'One-way light speed differs; we only measure round trip'");
Console.WriteLine("     - One-way is a synchronization choice (Reichenbach): c+ and c- can differ while the round");
Console.WriteLine("       trip is unchanged. A REAL anisotropy would show in the round trip; bound < 1e-17.");
Console.WriteLine();
Console.WriteLine("  E. 'Like air between plates'");
Console.WriteLine("     - Needs a fluid + a pressure reservoir. In vacuum radiation pressure is positive (outward);");
Console.WriteLine("       the only vacuum pull is the Casimir effect (quantum vacuum spectrum, not a flux).");
Console.WriteLine();
Console.WriteLine("  Bottom line: the idea contains one true statement (a flux gravitates, 2x) and three");
Console.WriteLine("  ingredients that standard physics does not support: a 0..1 quantized flux fraction, a");
Console.WriteLine("  direction from a radial flux, and a physical one-way light-speed anisotropy.");
