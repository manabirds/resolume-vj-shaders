/*{
  "DESCRIPTION": "L3_ROSETTE_001 - Symmetrical Gothic stained-glass rose window overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ROSETTE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 16.0 },
    { "NAME": "uLeadWidth", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.006, "MAX": 0.04 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.26, "MIN": 0.10, "MAX": 0.50 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.20, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.58, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.58, 0.22, 0.95, 1.0] },
    { "NAME": "uGoldRim", "TYPE": "color", "DEFAULT": [0.95, 0.72, 0.28, 1.0] }
  ]
}*/


const float PI = 3.14159265359;
const float TAU = 6.28318530718;


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed;
  float a = atan(uv.y, uv.x) + t * 0.22;


  float petals = floor(uPetals + 0.5);
  float sector = TAU / max(petals, 1.0);
  float localA = mod(a + sector * 0.5, sector) - sector * 0.5;
  float sectorIdx = floor((a + PI) / sector);


  float petalEdge = abs(localA) * (r + 0.15) - 0.14 * sin(clamp((r - uCenterGap) * 2.2, 0.0, PI));
  float aaPetal = max(fwidth(petalEdge), 0.002);
  float petalInside = 1.0 - smoothstep(-aaPetal, aaPetal, petalEdge);
  float petalLead = 1.0 - smoothstep(0.0, max(uLeadWidth, aaPetal * 1.8), abs(petalEdge));


  vec2 roundelCenter = vec2(0.70, 0.0);
  vec2 pLocal = vec2(cos(localA), sin(localA)) * r;
  float dRoundel = length(pLocal - roundelCenter) - 0.085;
  float aaRoundel = max(fwidth(dRoundel), 0.002);
  float roundelFill = 1.0 - smoothstep(-aaRoundel, aaRoundel, dRoundel);
  float roundelRim = 1.0 - smoothstep(0.0, max(uLeadWidth * 0.75, aaRoundel * 1.6), abs(dRoundel));


  float ring1 = 1.0 - smoothstep(0.0, max(uLeadWidth * 0.85, 0.004), abs(r - uCenterGap));
  float ring2 = 1.0 - smoothstep(0.0, max(uLeadWidth * 0.75, 0.004), abs(r - 0.56));
  float ring3 = 1.0 - smoothstep(0.0, max(uLeadWidth * 1.0, 0.004), abs(r - 0.84));


  float windowMask = smoothstep(uCenterGap, uCenterGap + 0.03, r) * (1.0 - smoothstep(0.84, 0.87, r));
  float wave = 0.55 + 0.45 * sin(sectorIdx * 1.7 + r * 7.0 - t * 2.5 + uAudioLow * 1.2);
  float paneLight = (petalInside * 0.78 + roundelFill * 0.95) * windowMask * (0.42 + 0.58 * wave + 0.35 * uAudioLow);


  vec3 paneColor = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(sectorIdx * 0.9 + t));
  vec3 goldLead = uGoldRim.rgb * (ring1 + ring2 * 0.8 + ring3 + roundelRim * 0.9 + petalLead * 0.55 * windowMask);
  goldLead *= (0.48 + 0.42 * uAudioHigh);


  vec3 raw = paneColor * paneLight + goldLead;
  vec3 tone = raw / (vec3(1.0) + raw);


  float lum = max(tone.r, max(tone.g, tone.b));
  float alpha = clamp(lum * 1.25, 0.0, 1.0) * smoothstep(uCenterGap - 0.02, uCenterGap + 0.01, r);
  alpha = smoothstep(0.02, 0.22, alpha) * alpha;
  gl_FragColor = vec4(tone, alpha);
}
