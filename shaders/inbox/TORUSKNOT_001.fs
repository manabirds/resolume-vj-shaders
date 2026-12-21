/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Torus Knot Neon Tube Effect",
  "CATEGORIES": [
    "TORUSKNOT",
    "Overlay"
  ],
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
  ],
  "CREDIT": "Expert VJ Shader"
}*/
#define TWO_PI 6.28318530718

mat2 rot2(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    vec3 col = vec3(0.0);
    float minDist = 1e5;
    float minZ = 1e5;
    
    const int STEPS = 40;
    for(int i = 0; i < STEPS; i++) {
        float theta = float(i) * TWO_PI / float(STEPS);
        float p = uKnotP;
        float q = uKnotQ;
        
        float r = 0.5 + 0.1 * cos(q * theta);
        vec3 pos = vec3(
            r * cos(p * theta),
            r * sin(p * theta),
            0.2 * sin(q * theta)
        );
        
        pos.xz *= rot2(t);
        pos.yz *= rot2(t * 0.7);
        
        pos.z += 1.8;
        
        vec2 proj = pos.xy / pos.z;
        float d = length(uv - proj);
        
        if(d < minDist) {
            minDist = d;
            minZ = pos.z;
        }
    }
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float tubeWidth = uTubeRadius * (1.0 + 0.8 * audioBoost);
    
    float glow = smoothstep(tubeWidth + 0.02, tubeWidth, minDist);
    float core = smoothstep(tubeWidth * 0.3, 0.0, minDist);
    
    vec3 neonCyan = vec3(0.0, 0.9, 1.0);
    vec3 royalViolet = vec3(0.5, 0.1, 0.9);
    vec3 whiteCol = vec3(1.0);
    
    float depthAtten = clamp(2.5 / (minZ * minZ), 0.2, 1.5);
    
    col += neonCyan * glow * depthAtten;
    col += royalViolet * glow * 0.5 * depthAtten;
    col += whiteCol * core * (1.0 + audioBoost * 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = 1.0;
    if(uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
