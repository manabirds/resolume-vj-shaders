/*{ "ISFVSN": "2.0", "CATEGORIES": [ "STARFIELD" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    
    if (r > uSpread) {
        for (int i = 0; i < 4; i++) {
            float fi = float(i);
            float id = floor(a * (uDensity * 5.0) + fi * 12.3);
            float speedFactor = 1.0 + hash(id) * 2.0;
            float pos = fract(t * speedFactor + hash(id * 7.1));
            float dist = abs(r - pos * 0.8);
            float trail = smoothstep(uTrailLength, 0.0, pos - r) * smoothstep(0.02, 0.0, dist);
            col += vec3(0.2, 0.7, 1.0) * trail * (1.0 + audio * 1.5);
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
