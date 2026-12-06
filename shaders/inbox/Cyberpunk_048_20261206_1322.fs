/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D perspective neon hexagonal gates with volumetric bloom for festival mainstage LED overlay.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "gateScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.6, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  vec3 finalColor = vec3(0.0);
  float t = TIME * speed * 2.2;
  float spacing = 2.0 / gateDensity;
  
  // Forward travel perspective layering (front-to-back ray accumulation)
  for (int i = 1; i <= 24; i++) {
    float fi = float(i);
    float z = mod(fi * 0.5 - t, 12.0);
    if (z <= 0.15) z += 12.0;
    
    // 3D perspective projection
    float scale = 1.6 / (z * 0.45 + 0.35);
    vec2 p = uv * scale;
    
    // Z-dependent rotation and animated twist
    float rotAngle = z * twistAmount * 0.35 + sin(TIME * pulseSpeed * 0.8 + z * 0.5) * 0.2;
    p = rot(rotAngle) * p;
    
    // Hexagonal ring distance
    float hexR = gateScale * 1.05;
    float d = abs(sdHexagon(p, hexR)) - beamWidth;
    
    if (d < 0.35) {
      // Distance attenuation & fog
      float depthFade = smoothstep(12.0, 1.0, z) * smoothstep(0.15, 0.6, z);
      
      // Vivid complementary neon palette: Hot Magenta (0.85) to Electric Cyan (0.5)
      float hue = fract(0.85 - z * 0.07 + hueShift + sin(TIME * 0.5) * 0.1);
      vec3 neonBase = hsv2rgb(vec3(hue, 0.95, 1.0));
      vec3 neonCore = mix(neonBase, vec3(1.0, 1.0, 1.0), 0.65);
      
      // Multi-layer volumetric glow profile
      float sharpEdge = smoothstep(0.015, 0.0, max(d, 0.0));
      float innerGlow = exp(-abs(d) * 38.0) * 1.8;
      float outerBloom = exp(-abs(d) * 9.0) * 0.65;
      
      vec3 ringCol = (neonCore * sharpEdge + neonBase * (innerGlow + outerBloom)) * glowIntensity * depthFade;
      
      // Soft highlight compression & additive blend
      finalColor += ringCol;
    }
  }
  
  // High-contrast tonemap to prevent blowout while retaining vivid neon
  finalColor = finalColor / (1.0 + finalColor * 0.25);
  
  // Layer 3 strict alpha convention
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, alpha);
}