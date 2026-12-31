/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Heavy Mecha Honeycomb Armor & Cyber Targeting Core with rotating mechanical rings and amber/cyan telemetry glow (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHA", "CYBER", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Core Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Armor Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;


  vec3 col = vec3(0.015, 0.02, 0.032);
  vec3 cyan = vec3(0.08, 0.94, 1.48);
  vec3 amber = vec3(1.48, 0.78, 0.12);
  vec3 steel = vec3(0.32, 0.45, 0.62);


  // Full-bleed hexagonal mecha armor plating
  vec2 hUv = uv * 6.5;
  vec2 r = vec2(1.0, 1.732);
  vec2 h = r * 0.5;
  vec2 a = mod(hUv, r) - h;
  vec2 b = mod(hUv - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  float hexD = abs(sdHex(gv, 0.42));
  float platePulse = 0.6 + 0.4 * sin(length(uv) * 5.0 - t * 2.4) + uAudioBass * 0.45;
  col += steel * exp(-hexD * 24.0) * 0.65 * uGlowGain;
  col += cyan * exp(-hexD * 38.0) * platePulse * 0.48 * uGlowGain;


  // Rotating mechanical iris rings
  vec2 p1 = uv * rot2(t * 0.42);
  vec2 p2 = uv * rot2(-t * 0.65);
  float dist = length(uv);
  float ang1 = atan(p1.y, p1.x);
  float ang2 = atan(p2.y, p2.x);


  float ringA = abs(dist - 0.46 - uAudioBass * 0.03);
  float segA = step(-0.2, sin(ang1 * 6.0));
  col += cyan * exp(-ringA * 32.0) * segA * (0.85 + uAudioHigh * 0.55) * uGlowGain;


  float ringB = abs(dist - 0.30);
  float segB = step(0.1, cos(ang2 * 12.0));
  col += amber * exp(-ringB * 36.0) * segB * (0.8 + uAudioBass * 0.6) * uGlowGain;


  // Central targeting core
  float crossH = exp(-abs(uv.y) * 42.0) * (1.0 - smoothstep(0.0, 0.14, abs(uv.x - 0.0)));
  float crossV = exp(-abs(uv.x) * 42.0) * (1.0 - smoothstep(0.0, 0.14, abs(uv.y - 0.0)));
  col += amber * (crossH + crossV) * 0.65 * uGlowGain;
  col += cyan * exp(-dist * 4.5) * (0.65 + uAudioBass * 0.8) * uGlowGain;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
