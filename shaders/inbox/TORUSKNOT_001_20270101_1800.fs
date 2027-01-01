/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A 3D parametric torus knot neon tube twists gracefully through pure pitch-black space with glowing rims. [Layer3 / Blend: Add or Screen]",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0},
    {"NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0},
    {"NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float minDist = 10.0;
  float pVal = uKnotP;
  float qVal = uKnotQ;
  
  // Fixed 40-segment loop for parametric knot SDF approximation
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * 0.15707963;
    float r0 = 0.5 + 0.1 * cos(qVal * phi);
    vec3 p3 = vec3(r0 * cos(pVal * phi), r0 * sin(pVal * phi), 0.2 * sin(qVal * phi));
    
    // Rotate 3D point
    float cX = cos(t), sX = sin(t);
    p3.yz = mat2(cX, -sX, sX, cX) * p3.yz;
    float cY = cos(t * 0.7), sY = sin(t * 0.7);
    p3.xz = mat2(cY, -sY, sY, cY) * p3.xz;
    
    vec2 projected = p3.xy * uScale / (1.0 + p3.z * 0.5);
    float d = length(uv - projected);
    minDist = min(minDist, d);
  }
  
  float audioMod = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioMid;
  float tube = smoothstep(uTubeRadius + audioMod * 0.01, 0.0, minDist);
  
  vec3 col = vec3(0.1, 0.9, 1.0) * tube * 1.5;
  col += vec3(0.7, 0.2, 0.9) * smoothstep(uTubeRadius * 0.4, 0.0, minDist);
  col += vec3(1.0) * smoothstep(uTubeRadius * 0.15, 0.0, minDist);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
