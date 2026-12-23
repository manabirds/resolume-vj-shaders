/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube.",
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
#ifdef GL_ES
precision highp float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioM = pow(clamp(audioMid, 0.0, 1.0), 2.5) * uAudioMid;
    
    uv /= uScale;
    vec3 col = vec3(0.0);
    
    float minDist = 10.0;
    const int SEGMENTS = 40;
    for (int i = 0; i < SEGMENTS; i++) {
        float phi = float(i) * (6.2831853 / float(SEGMENTS));
        float r = 0.5 + 0.1 * cos(uKnotQ * phi + t);
        vec3 pos = vec3(r * cos(uKnotP * phi), r * sin(uKnotP * phi), 0.2 * sin(uKnotQ * phi));
        
        // Rotate
        float c = cos(t), s = sin(t);
        vec3 pRot = vec3(pos.x * c - pos.z * s, pos.y, pos.x * s + pos.z * c);
        
        float dist = length(uv - pRot.xy);
        minDist = min(minDist, dist);
    }
    
    float tube = uTubeRadius / (minDist + 0.001);
    col = vec3(0.0, 0.9, 1.0) * tube * (1.0 + audioM * 2.0);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
