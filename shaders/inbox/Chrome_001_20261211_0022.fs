/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "chromaIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.8, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.28318 * (c * t + d + hueShift));
}

float heightMap(vec2 p) {
  float t = TIME * speed * 0.5;
  float h = sin(p.x * 2.0 + t) * cos(p.y * 2.0 + t);
  h += 0.5 * sin(p.x * 4.0 - t * 1.3 + p.y * 2.0);
  h += 0.25 * cos(length(p) * 6.0 - t * 2.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.5);
  
  // Analytical normals from heightmap
  vec2 e = vec2(0.01, 0.0);
  float h = heightMap(uv);
  vec3 normal = normalize(vec3(
    (heightMap(uv + e.xy) - heightMap(uv - e.xy)) / (2.0 * e.x),
    (heightMap(uv + e.yx) - heightMap(uv - e.yx)) / (2.0 * e.x),
    -0.5 / (glossiness + beat * 0.3)
  ));
  
  // Lighting vectors
  vec3 lightDir = normalize(vec3(sin(TIME * speed), cos(TIME * speed * 0.7), -1.0));
  vec3 viewDir = vec3(0.0, 0.0, -1.0);
  vec3 reflDir = reflect(-viewDir, normal);
  
  // Specular reflection & Fresnel
  float spec = pow(max(dot(reflDir, lightDir), 0.0), 32.0);
  float fresnel = pow(1.0 - max(dot(-viewDir, normal), 0.0), 3.0);
  
  // Iridescent metallic surface color
  vec3 iri = palette(h * 0.5 + fresnel * chromaIridescence + TIME * speed * 0.1);
  
  vec3 baseChrome = mix(vec3(0.05), tintColor.rgb, 0.3);
  vec3 col = mix(baseChrome, iri, 0.75);
  col += vec3(spec * 1.5);
  col += vec3(fresnel * 0.8) * iri;
  
  // Subtle vignette
  float r = length(gl_FragCoord.xy / RENDERSIZE.xy - 0.5);
  col *= smoothstep(0.8, 0.2, r * 0.8);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
