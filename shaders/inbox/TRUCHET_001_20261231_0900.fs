/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Interlocking Truchet tile arcs snake seamlessly across a stark black blueprint plane separated by open void islands while synchronized light pulses glide smoothly through rounded turns.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 scaledUV = uv * uScale;
    vec2 cellID = floor(scaledUV);
    vec2 gv = fract(scaledUV) - 0.5;
    float hash = fract(sin(dot(cellID, vec2(12.9898, 78.233))) * 43758.5453);
    if(hash > 0.5) gv.x = -gv.x;
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float dist = min(d1, d2);
    float line = smoothstep(uLineWidth, uLineWidth - 0.02, dist);
    float angle = atan(gv.y, gv.x);
    float pulse = sin(angle * 4.0 - t * 4.0 + hash * 6.28) * 0.5 + 0.5;
    vec3 col = vec3(0.1, 0.6, 0.9) * line + vec3(0.8, 0.95, 1.0) * line * pulse * (1.0 + audioL * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
