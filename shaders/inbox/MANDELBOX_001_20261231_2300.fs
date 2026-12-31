/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A lightweight raymarched fractal interior reveals endless box-folding geometric complexity.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.35,
      "MIN": 1.6,
      "MAX": 3.1
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uOrbitTint",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    
    vec3 ro = vec3(0.0, 0.0, t);
    vec3 rd = normalize(vec3(uv, 1.0 - length(uv) * 0.2));
    
    float d = 0.0;
    float minR = 10.0;
    const int MAX_STEPS = 42;
    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * d;
        p = mod(p + 2.0, 4.0) - 2.0;
        
        float r = length(p);
        minR = min(minR, r);
        
        float dr = 1.0;
        for (int j = 0; j < 5; j++) {
            p = clamp(p, -1.0, 1.0) * 2.0 - p;
            float r2 = dot(p, p);
            if (r2 < 0.5) {
                p *= 4.0;
                dr *= 4.0;
            } else if (r2 < 1.0) {
                p *= 1.0 / r2;
                dr *= 1.0 / r2;
            }
            p = p * uScale + vec3(0.1, -0.2, 0.3);
        } 
        float dist = (length(p) - 1.0) / abs(dr) + audioMod * 0.05;
        d += dist * 0.72;
        if (dist < 0.001 || d > 20.0) break;
    }
    
    vec3 col = vec3(0.1, 0.4, 0.9) * (minR * uGlow) + vec3(0.9, 0.2, 0.7) * (1.0 / (1.0 + d * d));
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
