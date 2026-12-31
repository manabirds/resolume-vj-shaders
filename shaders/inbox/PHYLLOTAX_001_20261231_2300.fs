/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A golden-ratio spiral of glowing diamond nodes unpacks from a dense central seed point.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.1, "MAX": 5.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265;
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
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float bass = shapedFft(audioBass);
    
    // Phyllotaxis analytical approximation
    float phi = 1.61803398875;
    float logR = log(max(r, 1e-3));
    float spiralPhase = uArmA * theta - uArmB * logR - t;
    
    float wave = sin(spiralPhase * phi * uScale);
    float nodeMask = smoothstep(0.7, 0.95, abs(wave));
    
    float d = abs(r - (mod(spiralPhase, TWO_PI) / TWO_PI));
    float aa = fwidth(r);
    float core = smoothstep(uNodeSize + aa, uNodeSize - aa, d);
    
    vec3 col = vec3(0.0);
    vec3 iceWhite = vec3(0.9, 0.95, 1.0);
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 violet = vec3(0.6, 0.1, 0.9);
    
    float intensity = nodeMask * core * (1.0 + bass * 1.5) * uGlow;
    col += mix(cyan, iceWhite, core) * intensity;
    col += violet * nodeMask * 0.4;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
