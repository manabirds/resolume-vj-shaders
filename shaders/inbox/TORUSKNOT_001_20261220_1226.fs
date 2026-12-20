/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Parametric Torus Knot Neon Tube Overlay",
  "TYPE": "FF_SOURCE",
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
vec3 getKnotPos(float phi, float p, float q, float scale) {
  float r = (0.5 + 0.3 * sin(q * phi)) * scale;
  return vec3(r * cos(p * phi), r * sin(p * phi), 0.3 * cos(q * phi) * scale);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  mat3 rotX = mat3(1.0, 0.0, 0.0, 0.0, cos(t*0.5), -sin(t*0.5), 0.0, sin(t*0.5), cos(t*0.5));
  mat3 rotY = mat3(cos(t*0.7), 0.0, sin(t*0.7), 0.0, 1.0, 0.0, -sin(t*0.7), 0.0, cos(t*0.7));
  mat3 rot = rotY * rotX;

  float minDist = 1000.0;
  float bestZ = 0.0;
  vec3 prevP = rot * getKnotPos(0.0, uKnotP, uKnotQ, uScale);
  
  for (int i = 1; i <= 40; i++) {
    float phi = float(i) * (6.2831853 / 40.0);
    vec3 currP = rot * getKnotPos(phi, uKnotP, uKnotQ, uScale);
    
    // Segment distance calculation
    vec2 pa = uv - prevP.xy;
    vec2 ba = currP.xy - prevP.xy;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    float d = length(pa - ba * h);
    
    if (d < minDist) {
      minDist = d;
      bestZ = mix(prevP.z, currP.z, h);
    }
    prevP = currP;
  }

  float audioBoost = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  float tube = uTubeRadius * (1.0 + audioBoost * 0.8);
  float lineGlow = tube / max(minDist, 0.0001);
  lineGlow = pow(lineGlow, 1.4);
  
  float zFactor = clamp((bestZ + 0.8) / 1.6, 0.2, 1.0);
  vec3 baseCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 1.0), sin(t + bestZ) * 0.5 + 0.5);
  baseCol += vec3(1.0) * pow(clamp(lineGlow * 0.1, 0.0, 1.0), 3.0); // Specular
  
  vec3 col = baseCol * lineGlow * zFactor;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
