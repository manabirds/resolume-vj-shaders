/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Rounded neon light arches recede into an endless vanishing point above a glossy wet reflective floor.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uArchSpacing",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uReflectBlur",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uFogDensity",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    float mid = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    p.y += 0.2;
    
    float depth = 1.0 / max(abs(p.y), 0.01);
    float z = depth + t;
    
    float archPattern = fract(z * uArchSpacing);
    float archLine = smoothstep(0.1, 0.0, abs(archPattern - 0.5)) * smoothstep(1.5, 0.2, abs(p.x));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.7, 1.0) * archLine * uGlow * (1.0 + bass);
    
    if (uv.y < -0.2) {
        col *= 0.6 + 0.4 * sin(p.x * 10.0 + t);
    }
    
    col *= exp(-depth * uFogDensity * 0.1);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
