/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Flowing iridescent light gradients bend and stretch into crisp vertical caustics behind a tightly spaced wall of refracting cylindrical fluted glass pillars.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    // Cylindrical rib partition
    float ribCoord = fract(uv.x * uRibs) - 0.5;
    float normalX = sin(ribCoord * 3.14159);
    
    vec2 warpedUV = uv + vec2(normalX * uRefraction * (1.0 + audioMod), sin(uv.y * 2.0 + t) * 0.1);
    
    vec3 col = 0.5 + 0.5 * cos(uIridescence * 3.14159 * (warpedUV.xyx + vec3(0.0, 0.33, 0.67) + t * 0.2));
    col *= (1.0 - abs(ribCoord) * 0.6);
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
