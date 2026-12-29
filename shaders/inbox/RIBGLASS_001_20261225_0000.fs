/*{ "ISFVSN": "2.0", "CATEGORIES": [ "RIBGLASS" ], "CREDIT": "Expert VJ", "DESCRIPTION": "Layer 4 Main Visual - Ribbed Glass Refraction Loop", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
precision mediump float;
vec3 cosinePalette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) { return a + b*cos( 6.28318*(c*t+d) ); }
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * uSpeed * 0.2, 8.0) / 8.0 * 6.28318;
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float ribCoord = fract(st.x * uRibs);
  float normalX = ribCoord - 0.5;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float refractOffset = normalX * (uRefraction + audioMod * 0.1);
  vec2 flowUV = vec2(st.x + refractOffset, st.y + sin(t + st.x * 2.0) * 0.2);
  float pattern = sin(flowUV.x * 10.0 + t) * cos(flowUV.y * 10.0 - t);
  vec3 col = cosinePalette(pattern * uIridescence + t*0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += vec3(0.1, 0.2, 0.3) * (1.0 - abs(normalX)*2.0);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
