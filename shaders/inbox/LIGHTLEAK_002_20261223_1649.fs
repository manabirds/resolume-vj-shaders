/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Cinematic anamorphic light leaks and bokeh flares.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 pos = vec2(sin(t * (0.5 + fi * 0.2) + fi) * 0.5, cos(t * (0.3 + fi * 0.15) - fi) * 0.3);
    vec2 d = uv - pos;
    d.x *= uStreakLength;
    float dist = length(d);
    float streak = 1.0 / (1.0 + dist * dist * 15.0);
    float bokeh = smoothstep(0.4, 0.0, dist);
    vec3 nodeColor = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.5, 0.1), uWarmth + sin(fi + t) * 0.2);
    col += nodeColor * (streak * 1.5 + bokeh * 0.8) * uGlow;
  }
  col *= (1.0 + audioBoost * 1.5);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
