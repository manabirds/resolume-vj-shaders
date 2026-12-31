/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hundreds of razor-crisp glowing diamond nodes arrange themselves along exact golden-angle phyllotaxis spirals over pure black, pulsing with shimmering waves that ride intersecting Fibonacci arms.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float audioLowShaped = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioMidShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float spiralWave = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
    float lattice = abs(spiralWave);
    float node = smoothstep(uNodeSize + audioLowShaped * 0.05, 0.0, lattice) / (r + 0.5);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * node * uGlow;
    col += vec3(0.8, 0.2, 1.0) * (1.0 - lattice) * 0.2 * (1.0 + audioMidShaped);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
