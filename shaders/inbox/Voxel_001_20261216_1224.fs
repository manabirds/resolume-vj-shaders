/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Isometric skew transform to hex-tile cubes
  mat2 iso = mat2(1.0, 0.57735027, 0.0, 1.15470054);
  vec2 p = iso * (uv * scale);
  vec2 id = floor(p);
  vec2 f = fract(p);

  // Subdivide rhombus into 3 cube faces
  float face = 0.0;
  vec3 normal = vec3(0.0, 1.0, 0.0);
  float edgeDist = 1.0;

  if (f.x + f.y < 1.0) {
    if (f.x > f.y) {
      face = 1.0; // Right face
      normal = vec3(0.866, 0.0, 0.5);
      edgeDist = min(f.y, 1.0 - f.x);
    } else {
      face = 2.0; // Left face
      normal = vec3(-0.866, 0.0, 0.5);
      edgeDist = min(f.x, 1.0 - f.y);
    }
  } else {
    face = 3.0; // Top face
    normal = vec3(0.0, 1.0, 0.0);
    edgeDist = min(1.0 - f.x, 1.0 - f.y);
  }

  // Wave height motion using loop-safe circular coordinates
  vec2 waveCoord = id * 0.25;
  float elevation = sin(waveCoord.x + cos(t) * 1.5) * cos(waveCoord.y + sin(t) * 1.5);
  elevation += sin(length(waveCoord) * 2.0 - t) * 0.5;
  elevation *= waveHeight * (1.0 + beat * 0.4);

  // Directional lighting
  vec3 lightDir = normalize(vec3(cos(t * 0.5), 1.5, sin(t * 0.5)));
  float diff = max(dot(normal, lightDir), 0.0);
  float shade = mix(0.15, 0.85, diff);
  if (face == 3.0) shade *= 1.25;
  if (face == 2.0) shade *= 0.7;

  // Palette & neon edges
  vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(id.x * 0.2 + id.y * 0.3 + t));
  baseCol = hsv2rgb(vec3(fract(hueShift + 0.5 + 0.5 * sin(id.x * 0.15 + t)), 0.85, 1.0));

  float edge = smoothstep(0.12, 0.01, edgeDist) * edgeGlow * (1.0 + beat * 0.5);
  vec3 col = baseCol * shade * 0.25 + baseCol * edge * 1.4;
  col += vec3(0.02, 0.02, 0.04); // Matte deep ambient

  gl_FragColor = vec4(col, 1.0);
}
