/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Dynamic full-screen RGB chromatic split waves and fast cyber data-streams", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float slice = floor(uv.y * sliceDensity + t * 5.0);
    float shift = sin(slice + t) * glitchIntensity * 0.1;
    
    vec2 uvR = uv + vec2(shift, 0.0);
    vec2 uvG = uv;
    vec2 uvB = uv - vec2(shift, 0.0);
    
    float patternR = sin(uvR.x * 10.0 + t * 4.0) * cos(uvR.y * 10.0);
    float patternG = sin(uvG.x * 12.0 - t * 3.0) * cos(uvG.y * 8.0);
    float patternB = sin(uvB.x * 8.0 + t * 5.0) * cos(uvB.y * 12.0);
    
    vec3 col = vec3(patternR, patternG, patternB) * primaryColor.rgb * glowIntensity;
    col += vec3(0.0, 0.5, 1.0) * abs(shift) * 2.0;
    
    gl_FragColor = vec4(col, 1.0);
}
