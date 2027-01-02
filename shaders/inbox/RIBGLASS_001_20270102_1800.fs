/*{ "ISFVSN": "2.0", "DESCRIPTION": "Iridescent liquid light gradients refract through vertical fluted ribbed glass pillars spanning the entire viewport.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float ribCoord = fract(uv.x * uRibs);
  float normal = sin(ribCoord * 6.2831853);
  vec2 refUV = uv + vec2(normal * uRefraction, 0.0);
  vec3 col = 0.5 + 0.5 * cos(uIridescence * 6.2831853 * (refUV.y + t * 0.1 + vec3(0.0, 0.33, 0.67)));
  col *= (1.0 + audioMod * 0.8);
  gl_FragColor = vec4(col, 1.0);
}
