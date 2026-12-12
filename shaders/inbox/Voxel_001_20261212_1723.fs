/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 15.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "topColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "sideColor", "TYPE": "color", "DEFAULT": [0.8, 0.1, 0.9, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));

  // Isometric coordinate transformation (30-degree shear)
  mat2 isoMat = mat2(1.73205, 1.0, -1.73205, 1.0);
  vec2 iso = isoMat * uv * gridScale;
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  // Height wave modulation
  float distOrigin = length(id * 0.12);
  float wave = sin(distOrigin * 3.14159 - t + dot(tCirc, vec2(0.5))) * waveHeight;
  wave += audioBass * 0.35;

  // Hexagonal isometric cube face classification
  float d1 = dot(f, vec2(0.5, 0.866025));
  float d2 = dot(f, vec2(-0.5, 0.866025));
  float d3 = dot(f, vec2(1.0, 0.0));

  // 3-Face directional shading
  float topFace = step(0.0, -d1) * step(0.0, -d2);
  float leftFace = step(0.0, d1) * step(0.0, -d3);
  float rightFace = step(0.0, d2) * step(0.0, d3);

  // Wireframe edge highlight
  float edge = smoothstep(0.48, 0.5, max(abs(d1), max(abs(d2), abs(d3))));

  vec3 col = topColor.rgb * (0.8 + wave * 0.3) * topFace;
  col += sideColor.rgb * 0.45 * leftFace;
  col += sideColor.rgb * 0.25 * rightFace;
  col += mix(topColor.rgb, vec3(1.0), 0.5) * edge * edgeGlow * (1.2 + audioHigh * 0.5);

  // Soft vignetting
  col *= smoothstep(1.3, 0.3, length(uv));

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
  col = mix(col, col * hCol * 1.3, 0.35);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
