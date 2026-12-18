/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGridSize", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uHeightScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * speed, 8.0) / 8.0;
    float theta = tLoop * 6.2831853;
    vec2 tCircle = vec2(cos(theta), sin(theta));

    vec2 gridUV = uv * uGridSize + vec2(tCircle.x * 2.0, tCircle.y * 2.0);
    vec2 cell = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;

    float wave = sin(cell.x * 0.5 + tCircle.x * 3.14159) * cos(cell.y * 0.5 + tCircle.y * 3.14159);
    float h = (wave + 1.0) * 0.5 * uHeightScale + audioMed * 0.5;

    vec3 col = vec3(0.02, 0.02, 0.05);
    float distToCenter = length(f);
    
    if (distToCenter < 0.35 + h * 0.1) {
        vec3 topColor = vec3(0.0, 0.8, 1.0);
        vec3 sideColor = vec3(0.8, 0.0, 0.6);
        float shade = mix(0.4, 1.0, f.y + 0.5);
        col = mix(sideColor, topColor, f.x + 0.5) * shade * (0.8 + h * 0.2);
    }

    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
