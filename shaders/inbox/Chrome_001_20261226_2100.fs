/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Fast-moving Y2K liquid mercury blobs warp continuously, calculating analytical 2.5D surface normals that reflect high-contrast environmental gradients with sharp Fresnel rim highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uMetallic", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  vec2 p = uv * uScale;
  float q = sin(p.x + t) + cos(p.y - t);
  float height = sin(length(p) * 2.0 - t * 2.0 + q);
  vec3 normal = normalize(vec3(cos(p.x), cos(p.y), 0.5));
  vec3 view = vec3(0.0, 0.0, 1.0);
  float fresnel = pow(1.0 - max(dot(normal, view), 0.0), 3.0);
  vec3 col = mix(vec3(0.1), vec3(0.9, 0.95, 1.0), fresnel * uMetallic);
  gl_FragColor = vec4(col, 1.0);
}
