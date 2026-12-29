/*{ "ISFVSN": "2.0", "CATEGORIES": [ "SILKMARBLE" ], "CREDIT": "Expert VJ", "DESCRIPTION": "Layer 4 Main Visual - Two-stage Domain Warping Silk Marble", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
float noise(vec2 p) {
  return sin(p.x * 10.0) * cos(p.y * 10.0);
}
float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for(int i=0; i<3; i++) {
    f += w * noise(p);
    p *= 2.0;
    w *= 0.5;
  }
  return f;
}
vec3 cosinePalette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) { return a + b*cos( 6.28318*(c*t+d) ); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.2, 8.0) / 8.0 * 6.28318;
  vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.5;
  vec2 q = vec2(fbm(p), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + t*0.1), fbm(p + uWarpDepth * q + vec2(8.3, 2.8)));
  float f = fbm(p + r);
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = cosinePalette(f * 2.0 + audioMod, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += vec3(f * uSheen);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
