/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parametric 3D torus knot neon tube with dynamic Z-depth.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 getKnot(float t, float p, float q) {
  float r = 0.6 + 0.35 * cos(q * t);
  return vec3(r * cos(p * t), r * sin(p * t), -0.4 * sin(q * t));
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float midKick = shapeAudio(max(uAudioMid, audioMed));
  
  mat3 rot = mat3(cos(loop), 0.0, sin(loop), 0.0, 1.0, 0.0, -sin(loop), 0.0, cos(loop));
  float pitch = sin(loop * 0.7) * 0.5;
  mat3 rotX = mat3(1.0, 0.0, 0.0, 0.0, cos(pitch), -sin(pitch), 0.0, sin(pitch), cos(pitch));
  rot = rot * rotX;
  
  vec3 col = vec3(0.0);
  vec3 prevP = rot * getKnot(0.0, uKnotP, uKnotQ) * uScale;
  vec2 prevScreen = prevP.xy / (prevP.z + 2.5);
  
  for (int i = 1; i <= 40; i++) {
    float t = float(i) * (6.2831853 / 40.0);
    vec3 currP = rot * getKnot(t, uKnotP, uKnotQ) * uScale;
    vec2 currScreen = currP.xy / (currP.z + 2.5);
    
    float d = sdSeg(uv, prevScreen, currScreen);
    float zWeight = smoothstep(-1.0, 1.0, currP.z);
    float thickness = uTubeRadius * (1.0 + 0.5 * midKick);
    float glow = thickness / (d * d * 50.0 + thickness);
    
    vec3 c = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.1, 1.0), float(i) / 40.0);
    c += vec3(1.0) * pow(glow, 3.5) * (1.0 + 2.0 * midKick);
    col += c * glow * (0.4 + 0.6 * zWeight);
    
    prevScreen = currScreen;
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
