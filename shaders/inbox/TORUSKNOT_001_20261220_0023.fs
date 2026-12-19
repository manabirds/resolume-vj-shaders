/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Torus Knot Neon Tube",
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
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;

    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec3 col = vec3(0.0);
    float minDist = 1e5;
    float bestZ = 0.0;
    
    const int STEPS = 40;
    for (int i = 0; i < STEPS; i++) {
        float phi = float(i) * (6.2831853 / float(STEPS));
        float r = 0.5 + 0.1 * cos(uKnotQ * phi);
        vec3 p = vec3(r * cos(uKnotP * phi), r * sin(uKnotP * phi), 0.25 * sin(uKnotQ * phi));
        
        p.xz *= rot(t);
        p.xy *= rot(t * 0.7);
        
        // Perspective projection
        float z = p.z + 2.0;
        vec2 proj = p.xy / z;
        
        float d = length(uv - proj);
        if (d < minDist) {
            minDist = d;
            bestZ = z;
        }
    }
    
    float tube = smoothstep(uTubeRadius + 0.005, uTubeRadius, minDist);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float glow = (0.01 / (minDist + 0.005)) * (0.5 + 0.5 * audioBoost);
    
    vec3 baseCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.1, 0.9), 0.5 + 0.5 * sin(t));
    col = baseCol * tube + vec3(0.1, 0.8, 1.0) * glow;
    col += vec3(1.0) * smoothstep(uTubeRadius * 0.5, 0.0, minDist) * (1.0 + 2.0 * audioBoost);
    
    // Black floor clipping
    col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
