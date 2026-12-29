/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "High-contrast concentric polar wave rings slice sharply through a continuously rotating parallel line grating, generating razor-edged hyperbolic moire interference petals against pure pitch-black space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 28.0,
      "MIN": 5.0,
      "MAX": 80.0
    },
    {
      "NAME": "uOffset",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uAudioFFT",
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
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float audioMod = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float wave1 = sin(r * uDensity - t * 3.14159);
    float rotA = a + t * 0.2;
    float wave2 = sin((uv.x * cos(rotA) - uv.y * sin(rotA)) * uDensity * 0.8);
    
    float pattern = abs(wave1 * wave2);
    pattern = pow(pattern, uSharpness * (0.5 + audioMod * 0.5));
    
    col += vec3(0.2, 0.9, 1.0) * pattern;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
