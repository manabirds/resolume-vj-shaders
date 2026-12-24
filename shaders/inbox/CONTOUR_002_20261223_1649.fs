/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines with pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float topoNoise(vec2 p) {
    return sin(p.x * 3.0) * cos(p.y * 3.0) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale + vec2(0.0, uv.y * uTilt) + tCircle * 0.2;
    float h = topoNoise(p);
    
    float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float contours = abs(fract(h * uLevels) - 0.5) / max(fwidth(h * uLevels), 1e-4);
    float contourLine = smoothstep(0.8, 1.0, 1.0 - contours) * (1.0 + audioMid * 2.0);
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.0, 0.8, 1.0);
    vec3 gold = vec3(1.0, 0.8, 0.2);
    
    col += mix(cyan, gold, h) * contourLine;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
