/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser scan beams and volumetric streaks",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 1.0,
      "MAX": 16.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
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
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec3 col = vec3(0.0);
    int count = int(uBeamCount);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) break;
        float fi = float(i);
        float angle = fi * (3.14159265 / uBeamCount) + t * (mod(fi, 2.0) == 0.0 ? 0.5 : -0.3);
        
        vec2 p = uv;
        p *= rot(angle);
        
        float dist = abs(p.y);
        float core = pow(uSharpness / (dist * uSharpness * 40.0 + 1.0), 1.8);
        
        float sweep = sin(t * 2.0 + fi * 1.5) * uSpread;
        float longitudinal = exp(-abs(p.x - sweep) * 3.0);
        
        vec3 beamCol = mix(vec3(1.0, 0.2, 0.5), vec3(0.1, 0.8, 1.0), fract(fi * 0.3 + t * 0.1));
        col += beamCol * core * longitudinal * (1.0 + uAudioLow * 1.5);
    }
    
    // ACES filmic tonemapping approximation
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.01, 0.05, max(col.r, max(col.g, col.b)));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
