/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Bright vibrant Pop festival VJ visual with glossy candy 3D lighting", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed, 8.0);
    
    float r = length(uv);
    float star = abs(sin(atan(uv.y, uv.x) * 5.0 + t)) * 0.2;
    float d = abs(r - (0.3 + star));
    
    vec3 col = vec3(1.0, 0.4, 0.7) * (0.02 / (d + 0.01)) + vec3(0.4, 0.9, 1.0) * smoothstep(0.5, 0.0, r);
    
    gl_FragColor = vec4(col, 1.0);
}
