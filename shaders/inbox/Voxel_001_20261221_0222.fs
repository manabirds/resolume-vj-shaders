/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    uv *= gridScale;
    vec2 id = floor(uv);
    vec2 f = fract(uv) - 0.5;
    
    float wave = sin(id.x * 0.5 + id.y * 0.5 + t) * 0.5 + 0.5;
    wave += audioBass * 0.8;
    
    float dist = length(f);
    float cube = smoothstep(0.4, 0.38, dist);
    
    float heightShade = wave;
    vec3 topFace = edgeColor.rgb * heightShade;
    vec3 sideFace = vec3(0.05, 0.08, 0.12);
    
    vec3 col = mix(sideFace, topFace, cube);
    
    float edge = smoothstep(0.36, 0.38, dist) - smoothstep(0.38, 0.4, dist);
    col += edgeColor.rgb * edge * 2.0 * glowIntensity;
    
    float vignette = smoothstep(1.2, 0.2, length(uv / gridScale));
    col *= vignette;
    
    gl_FragColor = vec4(col, 1.0);
}
