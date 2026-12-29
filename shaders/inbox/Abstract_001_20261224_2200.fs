/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex and Flowing Liquid Ribbons. Layer 2 Background.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["Abstract", "Source"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audio = pow(clamp(audioMed + uAudioMed, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    p += tCircle * 0.5;
    
    float v = sin(p.x + t) + sin(p.y - t) + sin(p.x + p.y + tCircle.x);
    v = sin(v * 3.14159);
    
    vec3 col = vec3(0.5 + 0.5 * sin(v + vec3(0.0, 2.0, 4.0)));
    col *= (1.0 + audio * 1.5);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
