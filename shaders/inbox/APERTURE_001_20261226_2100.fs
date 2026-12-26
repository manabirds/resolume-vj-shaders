/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["Aperture", "Overlay"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A precision geometric optical iris shutter opens and closes its overlapping metallic blades, framing a clean dark center safe zone for DJ logos.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0},
    {"NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.35, "MAX": 1.0},
    {"NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 32.0, "MIN": 12.0, "MAX": 64.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed * 0.4, 8.0) / 8.0;
  float loopAngle = t * 2.0 * PI;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float openVal = clamp(uOpenAmount + 0.2 * sin(loopAngle) + 0.3 * kick, 0.35, 1.0);

  float bCount = floor(uBlades);
  float sector = 2.0 * PI / bCount;
  float a = mod(theta + loopAngle * 0.5, sector) - sector * 0.5;

  float bladeEdge = abs(a) - (openVal * 0.6 + 0.1 * r);
  float bladeDist = smoothstep(0.0, 0.03 / uScale, abs(bladeEdge));

  float ring = smoothstep(0.015, 0.0, abs(r - openVal * 0.5));
  float ticks = step(0.85, sin(theta * uTickDensity)) * step(openVal * 0.45, r) * step(r, openVal * 0.52);

  vec3 col = vec3(0.0);
  vec3 iceBlue = vec3(0.1, 0.8, 1.0);
  vec3 sapphire = vec3(0.05, 0.2, 0.8);
  vec3 whiteHot = vec3(0.9, 0.95, 1.0);

  col += iceBlue * (1.0 - bladeDist) * uGlow;
  col += whiteHot * ring * 1.5;
  col += sapphire * ticks * 2.0;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
