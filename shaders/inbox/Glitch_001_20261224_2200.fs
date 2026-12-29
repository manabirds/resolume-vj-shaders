/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Chromatic Shift and Neon Cyber Data-Stream. Layer 4 Main Visual.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["Glitch", "Source"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uGlitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float n = i.x + i.y * 57.0;
    return mix(mix(hash(n), hash(n + 1.0), f.x), mix(hash(n + 57.0), hash(n + 58.0), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float audio = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float slice = floor(uv.y * uScale + tCircle.x * 5.0);
    float glitchOffset = (hash(slice + floor(TIME * 10.0)) - 0.5) * uGlitchIntensity * 0.1 * (1.0 + audio);
    if (abs(hash(slice) - 0.5) < 0.3) {
        uv.x += glitchOffset;
    }
    
    vec2 st = uv * uScale;
    st.y += TIME * uSpeed * 2.0;
    
    float n = noise(st);
    float stream = step(0.7, sin(st.y * 2.0 + n * 6.28 + tCircle.y * 3.14));
    
    float r = noise(uv * 3.0 + vec2(0.05, 0.0) + tCircle);
    float g = noise(uv * 3.0);
    float b = noise(uv * 3.0 - vec2(0.05, 0.0) - tCircle);
    
    vec3 col = vec3(r, g, b) * stream;
    col += vec3(0.1, 0.8, 1.0) * smoothstep(0.4, 0.0, abs(uv.x)) * (0.5 + 0.5 * audio);
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
