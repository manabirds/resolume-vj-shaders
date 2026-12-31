/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vast deep-space nebula clouds swirl with ionized gas filaments and glittering micro-stardust particles.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uStarfield",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    }
  ]
}*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float res = mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
                    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
    return res;
}

float fbm(vec2 p) {
    float s = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        s += amp * noise(p);
        p *= 2.0;
        amp *= 0.5;
    }
    return s;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 flow = vec2(cos(t * 0.2), sin(t * 0.2)) * 0.5;
    float n = fbm(uv + flow);
    float r = pow(1.0 - abs(noise(uv * 2.0 - flow)), 3.0) * uDensity;
    
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    vec3 indigo = vec3(0.05, 0.02, 0.15);
    vec3 cyan = vec3(0.0, 0.6, 0.9);
    vec3 gold = vec3(0.9, 0.7, 0.2);
    
    col = mix(indigo, cyan, n);
    col += gold * r * (1.0 + audioMod * 2.0);
    
    float starHash = hash(gl_FragCoord.xy);
    if (starHash > 0.98) {
        col += vec3(1.0) * uStarfield * (sin(t * 10.0 + starHash * 10.0) * 0.5 + 0.5);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
