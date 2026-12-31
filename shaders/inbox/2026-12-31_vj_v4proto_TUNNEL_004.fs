/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero v4 Prototype: Hexagonal Megastructure Tunnel with Cosine Palette, resolution-independent AA, subtle dithering, and separated Bass/High audio response (zero extra raymarch cost).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "NEON", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uTwist", "LABEL": "Tunnel Twist", "TYPE": "float", "DEFAULT": 0.12, "MIN": -0.5, "MAX": 0.5 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}


// v4: Cosine Palette for richer, non-muddy gradients
vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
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
  float px = 1.5 / RENDERSIZE.y; // v4: resolution-independent AA width
  float travelZ = TIME * (3.2 * uSpeed + uAudioBass * 1.15);


  // v4: Deep ambient tint instead of flat pitch black
  vec3 col = vec3(0.012, 0.016, 0.042);


  float spacingZ = 1.65;
  for (int i = 0; i < 20; i++) {
    float fi = float(i);
    float zPos = floor((travelZ + fi * 0.72) / spacingZ) * spacingZ;
    float t = (zPos - travelZ) / 1.15;


    if (t > 0.0 && t < 30.0) {
      vec2 p = uv * (1.0 + t * 0.22);
      p *= rot2(zPos * uTwist + sin(TIME * 0.25) * 0.12);


      float rnd = hash21(vec2(zPos, 19.7));
      // Bass drives structural expansion
      float hexR = 1.55 + 0.14 * sin(zPos * 0.35 + TIME * 0.7) + uAudioBass * 0.08;
      float dHex = abs(sdHex(p, hexR));
      float dInner = abs(sdHex(p * rot2(0.523598), hexR * 0.84));


      // v4: Crisp AA rim + exponential volumetric glow
      float rimAA = 1.0 - smoothstep(0.0, px * (1.8 + t * 0.25), dHex - 0.012);
      float ringGlow = exp(-dHex * 16.0) * exp(-t * 0.055);
      float innerGlow = exp(-dInner * 22.0) * exp(-t * 0.065);


      float pulse = 0.80 + 0.28 * sin(TIME * 3.8 + zPos * 0.6) + uAudioBass * 0.55;
      float hiSpark = 1.0 + uAudioHigh * (0.85 + 0.45 * rnd);


      vec3 ringCol = cosPalette(
        zPos * 0.08 + TIME * 0.12,
        vec3(0.55, 0.52, 0.65),
        vec3(0.48, 0.46, 0.50),
        vec3(1.0, 1.0, 1.0),
        vec3(0.05, 0.38, 0.68)
      );


      col += ringCol * (ringGlow * 0.55 + rimAA * 0.42 * hiSpark) * pulse * uGlowGain;
      col += mix(ringCol, vec3(1.35, 1.42, 1.55), 0.38) * innerGlow * pulse * hiSpark * 0.30 * uGlowGain;
    }
  }


  float dist = length(uv);
  vec3 coreTint = cosPalette(TIME * 0.15, vec3(0.6, 0.55, 0.7), vec3(0.45, 0.42, 0.45), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += coreTint * exp(-dist * 2.4) * (0.62 + uAudioBass * 0.75) * uGlowGain;
  col += vec3(1.42, 1.46, 1.58) * exp(-dist * 6.8) * (0.45 + uAudioHigh * 0.35);


  // v3/v4 Tonemap + v4 subtle anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);


  gl_FragColor = vec4(col, 1.0);
}