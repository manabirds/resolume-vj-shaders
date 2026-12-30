/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Senbon Torii Night Shrine Tunnel with golden floating lanterns and vermilion sacred gates (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "NEO_JAPAN", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Walk Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Shrine Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLanternCount", "LABEL": "Lantern Pulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(153.21, 389.47));
  p += dot(p, p + 41.12);
  return fract(p.x * p.y);
}


float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}


float sdTorii(vec2 p, float s) {
  float pillarL = sdBox(p - vec2(-0.56 * s, -0.05 * s), vec2(0.065 * s, 0.72 * s));
  float pillarR = sdBox(p - vec2(0.56 * s, -0.05 * s), vec2(0.065 * s, 0.72 * s));
  float topBeam = sdBox(p - vec2(0.0, 0.62 * s), vec2(0.86 * s, 0.075 * s));
  float subBeam = sdBox(p - vec2(0.0, 0.40 * s), vec2(0.70 * s, 0.05 * s));
  return min(min(pillarL, pillarR), min(topBeam, subBeam));
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float travelZ = TIME * (2.2 * uSpeed + uAudioBass * 0.65);


  vec3 col = vec3(0.028, 0.006, 0.014);
  vec3 vermilion = vec3(1.48, 0.16, 0.05);
  vec3 gold = vec3(1.45, 0.92, 0.18);
  vec3 warmWhite = vec3(1.38, 1.22, 0.92);


  float spacingZ = 1.45;
  for (int i = 0; i < 18; i++) {
    float fi = float(i);
    float zPos = floor((travelZ + fi * 0.62) / spacingZ) * spacingZ;
    float t = (zPos - travelZ) / 1.1;


    if (t > 0.0 && t < 26.0) {
      float scale = 1.0 + t * 0.28;
      vec2 p = uv * scale;
      p.y += 0.08;


      float d = sdTorii(p, 1.0);
      float fade = exp(-t * 0.075);
      float pulse = 0.85 + 0.25 * sin(TIME * 2.8 + zPos * 0.8) + uAudioBass * 0.55;


      float gateGlow = exp(-max(d, 0.0) * 18.0);
      float gateCore = (1.0 - smoothstep(0.0, 0.025, d));


      col += vermilion * (gateGlow * 0.58 + gateCore * 0.85) * fade * pulse * uGlowGain;


      // Golden lantern pairs on each torii gate
      vec2 lanL = p - vec2(-0.56, 0.28);
      vec2 lanR = p - vec2(0.56, 0.28);
      float dLan = min(length(lanL), length(lanR)) - 0.065;
      float lanGlow = exp(-max(dLan, 0.0) * 14.0) * (0.7 + 0.3 * sin(TIME * 4.0 + zPos * 2.3)) * uLanternCount;
      col += gold * lanGlow * fade * 0.62 * uGlowGain;
      col += warmWhite * (1.0 - smoothstep(0.0, 0.02, dLan)) * fade * 0.45;
    }
  }


  // Deep sanctuary horizon glow
  float centerR = length(uv);
  col += gold * exp(-centerR * 2.6) * (0.58 + uAudioBass * 0.65) * uGlowGain;
  col += vermilion * exp(-centerR * 4.8) * 0.42;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}