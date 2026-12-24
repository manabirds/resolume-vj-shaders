/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Faceted Crystal Dispersion Specular [Layer 4 Main Loop]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

mat2 rot(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  p = rot(loopT * 0.2) * p;

  // Rhombic / Triangular fracture facet grid
  vec2 fGrid = p * mat2(1.0, 0.57735, 0.0, 1.1547);
  vec2 id = floor(fGrid);
  vec2 fv = fract(fGrid) - 0.5;
  
  float h = hash21(id);
  float h2 = hash21(id + 73.1);
  
  // Facet normal
  vec3 n = normalize(vec3(fv.x, fv.y, 0.4 + 0.6 * h));
  n.xy = rot(loopT + h * 6.28) * n.xy;

  // Virtual specular lights
  vec3 lightDir = normalize(vec3(cos(loopT * 1.5), sin(loopT * 1.5), 1.2));
  vec3 lightDir2 = normalize(vec3(-cos(loopT), -sin(loopT), 0.8));
  
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, n);
  
  float spec1 = pow(max(dot(ref, lightDir), 0.0), 24.0);
  float spec2 = pow(max(dot(ref, lightDir2), 0.0), 16.0);
  float sparkle = (spec1 + spec2) * (1.0 + hi * 3.0) * uSparkle;

  // Prismatic Chromatic Dispersion
  vec3 col = vec3(0.0);
  for(int ch = 0; ch < 3; ch++) {
    float offset = (float(ch) - 1.0) * uDispersion;
    vec2 chUV = p + n.xy * offset;
    float facetLine = abs(fract(chUV.x) - 0.5) + abs(fract(chUV.y) - 0.5);
    float edge = 1.0 - smoothstep(0.0, 0.1, abs(facetLine - 0.5));
    
    if(ch == 0) col.r += edge * 0.7 + sparkle * 1.1;
    if(ch == 1) col.g += edge * 0.4 + sparkle * 0.9 + 0.1 * h;
    if(ch == 2) col.b += edge * 0.9 + sparkle * 1.4 + 0.2 * h2;
  }

  // Jewel palette enhancement (Sapphire, Cyan, Magenta)
  col = mix(col, vec3(0.1, 0.6, 1.0) * col.b + vec3(0.8, 0.1, 0.6) * col.r, 0.5);
  col += vec3(0.9, 0.95, 1.0) * pow(sparkle, 2.0) * 0.6;
  
  col *= smoothstep(1.4, 0.3, length(uv));
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
