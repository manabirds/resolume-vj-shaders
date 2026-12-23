/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Glossy liquid-chrome metaballs and neon rim lighting.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBlobCount",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 10.0
    },
    {
      "NAME": "uSmoothness",
      "TYPE": "float",
      "DEFAULT": 0.14,
      "MIN": 0.05,
      "MAX": 0.35
    },
    {
      "NAME": "uChromeContrast",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.5,
      "MAX": 3.0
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
#ifdef GL_ES
precision highp float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioL = pow(clamp(audioLow, 0.0, 1.0), 2.5) * uAudioLow;
    
    float phi = 0.0;
    vec2 grad = vec2(0.0);
    
    const int MAX_BLOBS = 10;
    for (int i = 0; i < MAX_BLOBS; i++) {
        if (float(i) >= uBlobCount) break;
        float fi = float(i);
        vec2 center = vec2(
            sin(t * 0.7 + fi * 1.5) * 0.4,
            cos(t * 0.5 + fi * 2.1) * 0.4
        );
        vec2 d = uv - center;
        float distSq = dot(d, d) + 0.01;
        float inv = (0.05 + audioL * 0.02) / distSq;
        phi += inv;
        grad += -2.0 * d * inv / distSq;
    }
    
    float surface = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, phi);
    vec3 normal = normalize(vec3(grad, 0.5));
    vec3 ref = reflect(vec3(0.0, 0.0, -1.0), normal);
    
    vec3 col = mix(vec3(0.1, 0.2, 0.4), vec3(0.8, 0.9, 1.0), ref.z * 0.5 + 0.5);
    col *= surface * uChromeContrast;
    col += vec3(0.0, 0.8, 1.0) * pow(clamp(1.0 - normal.z, 0.0, 1.0), 3.0);
    
    gl_FragColor = vec4(col, 1.0);
}
