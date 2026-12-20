/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Ionized Gas Nebula & Stardust Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash2(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise2(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash2(i + vec2(0,0)), hash2(i + vec2(1,0)), u.x),
             mix(hash2(i + vec2(0,1)), hash2(i + vec2(1,1)), u.x), u.y);
}
float fbm2(vec2 p) {
  float v = 0.0; float a = 0.55; mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 5; i++) { v += a * noise2(p); p = rot * p * 2.04; a *= 0.5; }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 loopOffset = vec2(cos(t), sin(t)) * 0.75;
  
  vec2 p = uv * uScale + loopOffset;
  float baseGas = fbm2(p);
  float ridge = pow(1.0 - abs(noise2(p * 2.5 + loopOffset) * 2.0 - 1.0), 3.0);
  
  float audioKick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.8;
  float gasDensity = (baseGas * uDensity + ridge * 0.8) * (1.0 + audioKick);
  
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (gasDensity * 0.4 + hueShift + vec3(0.65, 0.15, 0.05)));
  col *= gasDensity * 1.2;
  
  vec2 starGrid = fract(uv * 42.0) - 0.5;
  vec2 starID = floor(uv * 42.0);
  float sRnd = hash2(starID);
  float star = smoothstep(0.06, 0.0, length(starGrid)) * step(0.85, sRnd) * uStarfield;
  col += vec3(star) * (1.0 + 0.5 * sin(t * 3.0 + sRnd * 10.0));
  
  col = col / (col + vec3(0.9));
  gl_FragColor = vec4(col, 1.0);
}
