/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An undulating architectural wave of rising and falling isometric cubes projects sharp directional top and side shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  float h = sin(ip.x * 0.5 + t) * cos(ip.y * 0.5 + t) * (1.0 + uAudioBass);
  float box = max(abs(fp.x), abs(fp.y));
  float edge = smoothstep(0.4, 0.45, box);
  vec3 col = mix(vec3(0.0, 0.6, 0.9), vec3(0.9, 0.1, 0.8), h * 0.5 + 0.5) * (1.0 - edge);
  col += vec3(1.0) * smoothstep(0.48, 0.5, box) * uGlow;
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
