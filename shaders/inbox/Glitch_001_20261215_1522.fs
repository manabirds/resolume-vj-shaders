/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float slice = floor(p.y * density * 10.0 + sin(t * 2.0) * 5.0);
    float glitchOffset = step(0.8, fract(sin(slice + t) * 43758.5453)) * (glitchIntensity * 0.2);
    
    vec2 uvR = uv + vec2(0.015 + glitchOffset, 0.0);
    vec2 uvG = uv + vec2(-0.01 + glitchOffset * 0.5, 0.0);
    vec2 uvB = uv + vec2(0.0, -0.015);
    
    float gridR = step(0.9, fract(uvR.x * density + t));
    float gridG = step(0.9, fract(uvG.y * density - t));
    float gridB = step(0.9, fract((uvB.x + uvB.y) * density * 0.5 + t));
    
    vec3 col = vec3(gridR, gridG, gridB) * primaryColor.rgb;
    col += vec3(0.1, 0.4, 0.8) * (1.0 - length(p)) * 0.5;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
