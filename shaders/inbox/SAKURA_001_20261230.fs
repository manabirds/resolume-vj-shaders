/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Batch 19 Hero: Night sakura bokeh prism with multi-layer drifting cherry blossom petals and cyan-magenta neon bokeh (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SAKURA", "NEO_JAPAN", "LAYER4"],
  "INPUTS": [
    {
      "NAME": "uPetalSpeed",
      "LABEL": "Petal Speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 3.0
    },
    {
      "NAME": "uBloom",
      "LABEL": "Bloom Glow",
      "TYPE": "float",
      "DEFAULT": 1.15,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uHueShift",
      "LABEL": "Hue Shift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "LABEL": "Audio High",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/


const float PI = 3.14159265359;


float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


vec3 hueRotate(vec3 col, float shift) {
  float angle = shift * 6.2831853;
  const vec3 k = vec3(0.57735);
  float cosA = cos(angle);
  return col * cosA + cross(k, col) * sin(angle) + k * dot(k, col) * (1.0 - cosA);
}


float sdSakuraBlossom(vec2 p, float size) {
  float r = length(p);
  float a = atan(p.y, p.x);
  float petal = cos(a * 5.0) * 0.26 + 0.74;
  float notch = exp(-pow(sin(a * 2.5), 2.0) * 18.0) * 0.14;
  return r - size * (petal - notch);
}


float sdPetal(vec2 p, float size) {
  vec2 q = p;
  q.x *= 1.55;
  q.y -= size * 0.15;
  float d = length(q) - size;
  float notch = length(vec2(p.x, p.y - size * 0.92)) - size * 0.35;
  return max(d, -notch);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;


  vec3 baseNight = mix(vec3(0.04, 0.03, 0.11), vec3(0.14, 0.04, 0.14), 1.0 - smoothstep(0.0, 0.95, abs(uv.y)));
  vec3 sakuraPink = hueRotate(vec3(1.38, 0.48, 0.84), uHueShift);
  vec3 neonCyan = hueRotate(vec3(0.12, 0.88, 1.25), uHueShift);
  vec3 warmGold = vec3(1.25, 0.78, 0.35);


  vec3 col = baseNight;


  // Background neon bokeh orbs spanning full 16:9 frame
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 bUv = uv * (1.8 + fi * 0.45);
    bUv.x += TIME * (0.08 + fi * 0.03) * uPetalSpeed;
    bUv.y += sin(TIME * 0.25 + fi * 1.3) * 0.15;


    vec2 id = floor(bUv);
    vec2 f = fract(bUv) - 0.5;
    float rnd = hash21(id + fi * 19.3);


    vec2 offset = vec2(sin(TIME * 0.5 + rnd * 6.2831), cos(TIME * 0.4 + rnd * 9.12)) * 0.22;
    float d = length(f - offset);
    float rad = 0.16 + rnd * 0.18;
    float bokeh = (1.0 - smoothstep(rad * 0.55, rad, d)) * exp(-d * 2.2);
    float rim = exp(-abs(d - rad * 0.85) * 18.0) * 0.45;


    vec3 orbCol = mix(neonCyan, sakuraPink, smoothstep(0.25, 0.75, rnd));
    col += orbCol * (bokeh * 0.26 + rim * 0.22) * uBloom * (0.8 + uAudioHigh * 0.45);
  }


  // Hero large sakura silhouette bloom sweeping gently
  vec2 heroP = uv * rot2(TIME * 0.08);
  float dHero = sdSakuraBlossom(heroP, 0.48 + sin(TIME * 0.7) * 0.03);
  float heroEdge = exp(-abs(dHero) * 16.0);
  float heroFill = (1.0 - smoothstep(-0.02, 0.02, dHero));
  col += sakuraPink * heroFill * 0.24 * uBloom;
  col += mix(sakuraPink, warmGold, 0.4) * heroEdge * (0.75 + uAudioHigh * 0.65) * uBloom;


  // Multi-layer drifting sakura petals across entire 16:9 canvas
  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float scale = 3.2 + lf * 1.45;
    vec2 pUv = uv * scale;
    pUv.x -= TIME * (0.45 + lf * 0.22) * uPetalSpeed;
    pUv.y += TIME * (0.28 + lf * 0.14) * uPetalSpeed + sin(pUv.x * 0.8 + TIME * 1.2 + lf) * 0.25;


    vec2 id = floor(pUv);
    vec2 f = fract(pUv) - 0.5;
    float rnd = hash21(id + lf * 41.7);


    float rotA = TIME * (1.2 + rnd * 1.8) * uPetalSpeed + rnd * 6.2831;
    vec2 localP = (f - vec2((rnd - 0.5) * 0.28, (fract(rnd * 7.3) - 0.5) * 0.28)) * rot2(rotA);


    float d = sdPetal(localP, 0.13 + rnd * 0.07);
    float mask = (1.0 - smoothstep(0.0, 0.035, d));
    float glow = exp(-max(d, 0.0) * 12.0) * 0.35;


    vec3 petalTint = mix(sakuraPink, vec3(1.45, 0.88, 1.05), rnd * 0.5);
    col += petalTint * (mask * 0.95 + glow * (0.65 + uAudioHigh * 0.55)) * exp(-lf * 0.28) * uBloom;
  }


  col = 1.0 - exp(-col * 1.28);


  gl_FragColor = vec4(col, 1.0);
}