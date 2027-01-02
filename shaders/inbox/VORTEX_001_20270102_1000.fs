/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Turbulent plasma filaments twist along logarithmic spiral arms across the entire frame, accelerating smoothly inward down an incandescent swirling maelstrom funnel.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = max(length(uv), 0.001);
    float theta = atan(uv.y, uv.x);
    
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.7;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float logR = log(r) * uSpiral;
    float spiralCoord = logR - theta * uArms - t * 3.0;
    
    float filament = 0.0;
    vec2 np = vec2(cos(spiralCoord), sin(spiralCoord)) * 1.5 + vec2(logR * 0.5, theta * 2.0);
    for (int i = 1; i <= 4; i++) {
        float fi = float(i);
        float n = noise(np * fi + vec2(t * 0.5, -t * 0.3));
        filament += pow(1.0 - abs(n * 2.0 - 1.0), 2.5) / fi;
    }
    
    vec3 cCyan = vec3(0.05, 0.85, 0.95);
    vec3 cViolet = vec3(0.65, 0.15, 0.95);
    vec3 cGold = vec3(1.0, 0.8, 0.2);
    
    vec3 col = mix(cCyan, cViolet, sin(spiralCoord * 0.5) * 0.5 + 0.5);
    col = mix(col, cGold, filament * 0.8);
    col *= filament * uGlow * (1.0 / (r * 1.2 + 0.35));
    col += cGold * (exp(-r * 15.0) * (2.0 + bass * 4.0));
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
