/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Undulating Aurora Curtains",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = p * 2.02 + vec2(1.2, 0.7);
    a *= 0.5;
  }
  return v;
}

vec3 auroraPalette(float t) {
  // Emerald -> Cyan -> Royal Violet -> Magenta
  vec3 a = vec3(0.3, 0.5, 0.7);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.15, 0.55, 0.85);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  float midShimmer = pow(clamp(uAudioMid + audioMed * 0.6, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  // 4 constant layers of anisotropic vertical curtains
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float zOffset = fi * 0.35;
    
    // Anisotropic horizontally tight, vertically stretched UV
    vec2 curtainUV = vec2(uv.x * uScale + zOffset * 2.0 + tCircle.x * 0.3, uv.y * 0.25 + tCircle.y * 0.1);
    float curtainFBM = fbm(curtainUV * vec2(1.0, 0.3));
    
    // Undulating bottom edge
    float wave = sin(uv.x * 3.5 + t + fi) * 0.12 + cos(uv.x * 7.0 - t * 0.5) * 0.05;
    float baseLine = -uHeight + fi * 0.15 + wave;
    float distFromBase = uv.y - baseLine;
    
    if (distFromBase > 0.0) {
      // Sharp lower edge and exponential upward falloff
      float lowerEdge = smoothstep(0.0, 0.08, distFromBase);
      float upperFalloff = exp(-distFromBase * 3.5);
      float rayRays = pow(noise(vec2(uv.x * 12.0 + fi * 5.0, uv.y * 0.8 + t * 0.2)), 2.0);
      float curtainIntensity = lowerEdge * upperFalloff * (0.6 + 0.4 * curtainFBM + 0.5 * rayRays);
      
      vec3 layerColor = auroraPalette(fi * 0.25 + uv.y * 0.5 + t * 0.05);
      col += layerColor * curtainIntensity * (uIntensity + midShimmer * 1.8);
    }
  }
  
  // Dark sky compression and background cleanliness
  col = col / (1.0 + col * 0.4);
  
  gl_FragColor = vec4(col, 1.0);
}
