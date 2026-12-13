/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 } ] }*/
float rand(vec2 co){
    return fract(sin(dot(co.xy ,vec2(12.9898,78.233))) * 43758.5453);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec2 gridUV = uv * density;
    float row = floor(gridUV.y);
    float shift = step(0.8, rand(vec2(row, floor(t * 2.0)))) * glitchAmount * (0.5 + beat);
    
    vec2 shiftedUV = uv + vec2(shift * (rand(vec2(t, row)) - 0.5), 0.0);
    
    float wave = sin(shiftedUV.y * 50.0 + t * 4.0);
    vec3 col = vec3(0.0);
    
    col.r = smoothstep(0.4, 0.6, sin(shiftedUV.x * 20.0 + t + wave));
    col.g = smoothstep(0.4, 0.6, cos(shiftedUV.y * 20.0 - t));
    col.b = smoothstep(0.4, 0.6, sin((shiftedUV.x + shiftedUV.y) * 10.0 + t * 2.0));
    
    col *= (1.0 + audioBass * 0.8) * glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
