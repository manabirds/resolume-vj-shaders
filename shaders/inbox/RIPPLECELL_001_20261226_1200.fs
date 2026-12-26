/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Multi-source squared-amplitude standing-wave interference fields are quantized onto an anti-aliased diamond-square lattice against an absolute black backdrop. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 rotUv = mat2(cos(t*0.2), -sin(t*0.2), sin(t*0.2), cos(t*0.2)) * uv;
    vec2 gridUv = rotUv * uScale;
    vec2 gv = fract(gridUv) - 0.5;
    
    float waveSum = 0.0;
    for(int i = 0; i < 5; i++) {
        float angle = float(i) * 1.25663 + t * 0.5;
        vec2 center = vec2(cos(angle), sin(angle)) * 0.3;
        float dist = length(uv - center);
        waveSum += sin(dist * 15.0 - t * 3.0);
    }
    float sqAmp = waveSum * waveSum * 0.04;
    
    float lattice = abs(gv.x) + abs(gv.y);
    float border = smoothstep(0.02, 0.0, abs(lattice - uCellCollapse) - 0.02);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * sqAmp * uGlow + vec3(1.0, 0.2, 0.8) * border * 0.5;
    col /= (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
