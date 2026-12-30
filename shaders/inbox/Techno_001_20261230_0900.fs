/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Towering brutalist armor plating and hydraulic steel gates march endlessly forward under grazing cobalt spot lamps, snapping shut with violent pneumatic recoil on every hard percussive downbeat.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float box(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
  p.z += t;
  vec3 id = floor(p / 4.0);
  p = mod(p, 4.0) - 2.0;
  
  float d1 = box(p, vec3(1.2, 1.8, 0.8));
  float d2 = box(p + vec2(0.0, 0.0, sin(t * 4.0) * 0.2), vec3(0.9, 1.5, 0.9));
  
  return max(d1, -d2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 ro = vec3(0.0, 0.0, t * 2.0);
  vec3 rd = normalize(vec3(uv, 1.0));
  
  float d = 0.0;
  float acc = 0.0;
  for (int i = 0; i < 32; i++) {
    vec3 p = ro + rd * d;
    float dist = map(p, t);
    if (dist < 0.01 || d > 12.0) break;
    d += dist;
    acc += 1.0;
  }
  
  float audioBass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  float fog = clamp(d / 12.0, 0.0, 1.0);
  
  vec3 col = vec3(0.05, 0.08, 0.12) * (acc * 0.08);
  col += vec3(0.0, 0.6, 0.9) * (1.0 - fog) * (1.0 + audioBass * 2.0);
  
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
