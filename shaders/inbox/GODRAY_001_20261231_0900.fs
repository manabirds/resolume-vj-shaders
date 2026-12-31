/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Broad volumetric god rays pierce diagonally from an elevated off-axis aperture across billowing smoke clouds, carving constantly shifting shadow corridors through luminous atmospheric haze.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 sourcePos = vec2(uAngle, 1.2);
    vec2 dir = uv - sourcePos;
    float dist = length(dir);
    float theta = atan(dir.y, dir.x);
    float rayMod = sin(theta * uRayDensity + tCircle.x * 2.0) * 0.5 + 0.5;
    float hazeFbm = sin(uv.x * 4.0 + uv.y * 3.0 - tCircle.y * 1.5) * 0.5 + 0.5;
    float intensity = (rayMod * 0.7 + hazeFbm * 0.3) * uHaze / (dist * 1.5 + 0.2);
    intensity *= (1.0 + audioL * 1.5);
    vec3 col = intensity * mix(vec3(0.05, 0.2, 0.5), vec3(0.2, 0.8, 0.9), clamp(uv.y + 0.5, 0.0, 1.0));
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
