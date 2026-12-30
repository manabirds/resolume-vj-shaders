/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Intricate sacred polygonal tiling curves across a deep hyperbolic Poincare vault, where jewel-lit bevel edges shrink smoothly toward the frame perimeter under hypnotic Mobius conformal flow.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uTessellation", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// Complex multiplication & inversion for Mobius conformal transform
vec2 cInv(vec2 z) {
  float d = max(dot(z, z), 1e-6);
  return vec2(z.x, -z.y) / d;
}

vec2 cMul(vec2 a, vec2 b) {
  return vec2(a.x * b.x - a.y * b.y, a.x * b.y + a.y * b.x);
}

// Circle inversion
vec2 invertCircle(vec2 p, vec2 c, float r) {
  vec2 d = p - c;
  return c + d * (r * r / max(dot(d, d), 1e-5));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float kick = shapeAudio(uAudioLow);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  // Poincare disk rim limit
  float rDisk = length(uv);
  if (rDisk >= 0.98) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
    return;
  }
  
  // Mobius conformal flow translation along X axis
  vec2 a = vec2(sin(tLoop) * 0.35, 0.0);
  vec2 z = uv;
  // Mobius transform: (z - a) / (1 - conj(a)*z)
  vec2 num = z - a;
  vec2 den = vec2(1.0, 0.0) - cMul(vec2(a.x, -a.y), z);
  z = cMul(num, cInv(den));
  
  // Hyperbolic triangular / polygonal inversion iterations
  float dEdge = 1.0;
  float sym = uTessellation;
  float sector = 6.2831853 / sym;
  
  for (int i = 0; i < 4; i++) {
    float th = atan(z.y, z.x);
    th = mod(th + sector * 0.5, sector) - sector * 0.5;
    z = length(z) * vec2(cos(th), sin(th));
    
    // Inversion circle centered on hyperbolic boundary
    vec2 c = vec2(0.65, 0.0);
    float rad = 0.42;
    if (length(z - c) < rad) {
      z = invertCircle(z, c, rad);
    }
    dEdge = min(dEdge, abs(length(z - c) - rad));
  }
  
  // Edge wireframe and hyperbolic bevel glow
  float fw = max(fwidth(dEdge), 0.001);
  float lattice = smoothstep(0.015 + fw, 0.015 - fw, dEdge);
  float bevelGlow = exp(-dEdge * 38.0) * (1.0 + kick * 1.8);
  
  // Outer rim boundary falloff
  float rimFog = smoothstep(0.98, 0.75, rDisk);
  
  // Color palette: Sacred Sapphire, Radiant Gold, Core Ice-Cyan
  vec3 cSapphire = vec3(0.05, 0.25, 0.85);
  vec3 cGold = vec3(1.0, 0.75, 0.2);
  vec3 cCyan = vec3(0.0, 0.9, 1.0);
  
  vec3 col = mix(cSapphire, cGold, bevelGlow);
  col += lattice * cCyan * 1.8;
  col += bevelGlow * cCyan * 0.6;
  col *= rimFog * uGlow;
  
  // Tonemapping for deep HDR luminosity
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
