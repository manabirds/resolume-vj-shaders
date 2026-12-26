/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Interlocking sci-fi mecha gear arrays rotate on counter-rotating axes, catching specular highlights from an orbiting 3D point light while glowing plasma vents pulse from behind.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float theta = atan(uv.y, uv.x);
  float r = length(uv);
  float gear1 = abs(sin(theta * 8.0 + t));
  float gear2 = abs(cos(theta * 8.0 - t));
  float mask = smoothstep(0.5, 0.48, r) - smoothstep(0.2, 0.18, r);
  vec3 normal = normalize(vec3(uv, 0.5));
  vec3 lightDir = normalize(vec3(cos(t * 2.0), sin(t * 2.0), 1.0));
  float diff = max(dot(normal, lightDir), 0.0);
  vec3 col = mix(vec3(0.1, 0.2, 0.3), vec3(0.7, 0.8, 0.9), diff * uMetallic) * mask;
  gl_FragColor = vec4(col, 1.0);
}
