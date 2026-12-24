/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube on pure black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uKnotP",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uKnotQ",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 9.0
    },
    {
      "NAME": "uTubeRadius",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.4,
      "MAX": 1.6
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  float minDist = 1e5;
  float minZ = 0.0;
  
  float cX = cos(t), sX = sin(t);
  float cY = cos(t * 1.3), sY = sin(t * 1.3);
  
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * (6.2831853 / 40.0);
    float p = uKnotP;
    float q = uKnotQ;
    float r0 = 0.35 + 0.1 * cos(q * phi);
    
    vec3 pos = vec3(r0 * cos(p * phi), r0 * sin(p * phi), 0.15 * sin(q * phi));
    
    // Rotate X
    float y1 = pos.y * cX - pos.z * sX;
    float z1 = pos.y * sX + pos.z * cX;
    pos.y = y1; pos.z = z1;
    
    // Rotate Y
    float x2 = pos.x * cY + pos.z * sY;
    float z2 = -pos.x * sY + pos.z * cY;
    pos.x = x2; pos.z = z2;
    
    pos *= uScale;
    pos.z += 1.8;
    
    vec2 screenPos = pos.xy / pos.z;
    float d = length(uv - screenPos);
    if (d < minDist) {
      minDist = d;
      minZ = pos.z;
    }
  }
  
  float tube = smoothstep(uTubeRadius + audioBoost * 0.01, uTubeRadius * 0.2, minDist);
  float depthAtten = 1.0 / (minZ * minZ);
  
  col = vec3(0.0, 0.8, 1.0) * tube * depthAtten * 2.5;
  col += vec3(0.6, 0.1, 1.0) * tube * depthAtten * 1.5;
  col += vec3(1.0) * pow(tube, 3.0) * depthAtten * 2.0;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
