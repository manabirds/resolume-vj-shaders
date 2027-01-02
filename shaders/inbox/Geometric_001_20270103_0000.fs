/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Nested multi-sided sacred geometry polygons cascade into an infinite kaleidoscope tunnel pulsing with vibrant chromatic boundaries.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.15, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float a = 6.2831853 / uSides;
    theta = mod(theta, a) - a * 0.5;
    vec2 st = vec2(cos(theta), sin(theta)) * r;
    
    float z = fract(r * uZoom - t);
    float d = abs(st.x - 0.5);
    
    float pattern = smoothstep(0.05, 0.0, d) / (z + 0.1);
    
    float colorPhase = z * 6.2831853 + hueShift * 6.2831853;
    vec3 col = vec3(
        sin(colorPhase),
        sin(colorPhase + 2.0943),
        sin(colorPhase + 4.18879)
    ) * 0.5 + 0.5;
    
    col *= pattern * uGlow * (1.0 + audioBoost);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
