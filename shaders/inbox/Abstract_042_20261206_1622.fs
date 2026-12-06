/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "centerDamping", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 2.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot2D(float a) {
  float s = sin(a);
  float c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float dist = length(uv);
  
  // Vortex rotation
  float angle = dist * vortexTwist - TIME * speed * 0.5;
  vec2 p = rot2D(angle) * uv * scale;
  
  float t = TIME * speed * 0.8;
  
  // Iterative domain warping for fluid plasma ribbons
  vec2 q = p;
  for(int i = 1; i <= 3; i++) {
    float fi = float(i);
    q += (warpStrength / fi) * vec2(
      sin(fi * q.y + t + fi * 1.3),
      cos(fi * q.x - t * 0.9 + fi * 0.7)
    );
  }
  
  // Layered field calculation
  float f1 = sin(q.x * 2.0 + t) * cos(q.y * 2.0 - t * 0.5);
  float f2 = cos(length(q) * 2.5 - t * 1.2);
  float plasma = abs(f1 * 0.7 + f2 * 0.5);
  
  // High-contrast sharp luminous ribbons
  float ribbon = pow(clamp(1.0 - plasma, 0.0, 1.0), 4.0);
  float fineDetails = sin(q.x * 5.0 + q.y * 5.0 + t * 2.0) * 0.5 + 0.5;
  
  // Palette generation with shifting spectrum
  float hue = fract(hueShift + dist * 0.25 + ribbon * (0.3 * colorSpread) + t * 0.04);
  vec3 baseColor = hsv2rgb(vec3(hue, 0.92, 1.0));
  vec3 secondColor = hsv2rgb(vec3(fract(hue + 0.45), 0.95, 0.9));
  
  // Lighting and glow synthesis
  vec3 col = mix(baseColor, secondColor, fineDetails);
  col *= (ribbon * 2.5 + pow(plasma, 2.0) * 0.5) * glowIntensity;
  
  // Center suppression for layer 2 readability (clean background behind logos)
  float centerMask = smoothstep(0.08, 0.55, dist + (1.0 - centerDamping) * 0.4);
  col *= centerMask;
  
  // Dark space contrast enforcement & soft highlight compression
  col = max(col - 0.04, vec3(0.0));
  col = col / (1.0 + col * 0.7);
  
  // Layer 2 background: solid alpha
  gl_FragColor = vec4(col, 1.0);
}