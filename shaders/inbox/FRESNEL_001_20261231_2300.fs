/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lens rings refract light through sharp sawtooth annular prism bands.", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSweepSpeed, 8.0) / 8.0 * TWO_PI;
    float bass = shapedFft(uAudioBass);
    
    float ringPattern = fract(r * uRingDensity - t);
    float sawtooth = abs(ringPattern - 0.5) * 2.0;
    float lensRim = smoothstep(0.02, 0.0, abs(sawtooth - 0.5));
    
    float sweep = exp(-3.0 * abs(mod(theta - t, TWO_PI) - 3.14159));
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.1, 0.9, 1.0);
    vec3 gold = vec3(1.0, 0.8, 0.2);
    
    col += mix(cyan, gold, sawtooth) * lensRim * (1.0 + bass * 2.0) * uGlow;
    col += cyan * sweep * 0.8;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
