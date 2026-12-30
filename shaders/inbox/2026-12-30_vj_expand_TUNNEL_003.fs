/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: High-density Hexagonal Megastructure Neon Tunnel with layered depth rings, volumetric core glow, and audio-reactive pulse (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "NEON", "GEOMETRY", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uTwist", "LABEL": "Tunnel Twist", "TYPE": "float", "DEFAULT": 0.12, "MIN": -0.5, "MAX": 0.5 }
  ]
}*/


const float PI = 3.14159265359;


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


float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float travelZ = TIME * (3.2 * uSpeed + uAudioBass * 1.1);


  vec3 col = vec3(0.015, 0.012, 0.035);
  vec3 cyan = vec3(0.08, 0.92, 1.48);
  vec3 magenta = vec3(1.42, 0.14, 0.82);
  vec3 electricBlue = vec3(0.22, 0.45, 1.45);
  vec3 coreWhite = vec3(1.35, 1.38, 1.52);


  float spacingZ = 1.65;
  for (int i = 0; i < 20; i++) {
    float fi = float(i);
    float zPos = floor((travelZ + fi * 0.72) / spacingZ) * spacingZ;
    float t = (zPos - travelZ) / 1.15;


    if (t > 0.0 && t < 30.0) {
      vec2 p = uv * (1.0 + t * 0.22);
      p *= rot2(zPos * uTwist + sin(TIME * 0.25) * 0.12);


      float rnd = hash21(vec2(zPos, 19.7));
      float hexR = 1.55 + 0.14 * sin(zPos * 0.35 + TIME * 0.7);
      float dHex = abs(sdHex(p, hexR));
      float dInner = abs(sdHex(p * rot2(0.523598), hexR * 0.84));


      float angle = atan(p.y, p.x);
      float struts = exp(-abs(sin(angle * 3.0 + zPos * 0.1)) * 22.0) * (1.0 - smoothstep(hexR * 0.82, hexR * 1.05, length(p)));


      float ringGlow = exp(-dHex * 16.0) * exp(-t * 0.055);
      float innerGlow = exp(-dInner * 22.0) * exp(-t * 0.065);
      float pulse = 0.78 + 0.32 * sin(TIME * 3.8 + zPos * 0.6) + uAudioBass * 0.65;


      vec3 ringCol = mix(cyan, magenta, 0.5 + 0.5 * sin(zPos * 0.18 + TIME * 0.4));
      ringCol = mix(ringCol, electricBlue, step(0.65, rnd) * 0.45);


      col += ringCol * ringGlow * pulse * uGlowGain * 0.52;
      col += mix(magenta, coreWhite, 0.35) * innerGlow * pulse * uGlowGain * 0.28;
      col += cyan * struts * 0.18 * exp(-t * 0.06) * uGlowGain;
    }
  }


  float dist = length(uv);
  float horizon = exp(-dist * 2.4) * (0.65 + uAudioBass * 0.75) * uGlowGain;
  col += mix(cyan, magenta, 0.5 + 0.5 * sin(TIME * 0.5)) * horizon * 0.55;
  col += coreWhite * exp(-dist * 6.5) * 0.42;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}