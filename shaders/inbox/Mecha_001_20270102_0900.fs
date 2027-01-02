/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Heavy armored titanium shutter blades telescope around a spinning sci-fi turbine reactor while an orbiting point light sweeps razor-sharp metallic speculars across glowing plasma containment rings.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uBladeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uIrisOpen", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "uCorePulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioKick = shapeAudio(uAudioLow);

  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  float bladeRot = t * 1.5;
  float localPhi = phi - bladeRot;
  float sector = 6.2831853 / uBladeCount;
  float bladeIdx = floor(localPhi / sector);
  float inSector = mod(localPhi, sector) - sector * 0.5;

  float openRadius = uIrisOpen + 0.08 * sin(t * 2.0) + audioKick * 0.12;
  float bladeEdge = abs(inSector) * r - 0.012;
  bool isArmoredRing = (r > openRadius && r < 0.88);

  float turbineAngle = phi + t * 4.0;
  float turbineTeeth = sin(turbineAngle * 18.0);
  bool isTurbine = (r < openRadius && r > (openRadius - 0.12) && turbineTeeth > 0.0);

  vec2 lightPos = vec2(cos(t * 2.5), sin(t * 2.5)) * 0.65;
  vec3 lightDir = normalize(vec3(lightPos - uv, 0.45));
  vec3 norm = vec3(0.0, 0.0, 1.0);

  if (isArmoredRing) {
    norm = normalize(vec3(inSector * 3.0, (r - openRadius) * 2.0, 0.8));
  } else if (isTurbine) {
    norm = normalize(vec3(cos(turbineAngle * 18.0), sin(turbineAngle * 18.0), 0.5));
  }

  float diff = max(0.08, dot(norm, lightDir));
  vec3 halfVec = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(0.0, dot(norm, halfVec)), 32.0);

  vec3 col = vec3(0.0);
  if (isArmoredRing) {
    col = vec3(0.25, 0.28, 0.35) * diff + vec3(spec * 0.9);
    col *= smoothstep(0.0, 0.015, bladeEdge);
  } else if (isTurbine) {
    col = vec3(0.55, 0.48, 0.38) * diff + vec3(spec * 1.2);
  }

  float plasmaCore = 0.04 / max(abs(r - 0.08), 0.005) * uCorePulse * (1.0 + audioKick * 1.5);
  float ringGlow = 0.015 / max(abs(r - openRadius), 0.005);
  vec3 plasmaCol = 0.5 + 0.5 * cos(6.28318 * (hueShift + vec3(0.55, 0.8, 1.0)));
  col += plasmaCol * (plasmaCore + ringGlow);

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
