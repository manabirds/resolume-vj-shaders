/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Jagged electric discharge filaments shoot outward from a central glowing core into ambient dark space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uArcCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTurbulence",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.3,
      "MAX": 1.2
    },
    {
      "NAME": "uAudioHigh",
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
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float arcs = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uArcCount) break;
        float fi = float(i);
        float angleOffset = fi * (6.2831853 / uArcCount);
        float wave = sin(theta * 3.0 + t * (1.0 + fi * 0.2) + fi) * uTurbulence;
        float dist = abs(theta - angleOffset + wave * 0.2);
        arcs += smoothstep(0.1, 0.0, dist) * smoothstep(uRadius, 0.0, r);
    }
    
    vec3 col = vec3(0.0);
    col += vec3(0.5, 0.1, 0.9) * arcs;
    col += vec3(0.1, 0.8, 1.0) * arcs * (1.0 + high);
    col += vec3(1.0) * smoothstep(0.1, 0.0, r);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, lum);
    
    gl_FragColor = vec4(col, alpha);
}
