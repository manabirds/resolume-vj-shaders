/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    float minZ = -10.0;
    float cX = cos(t);
    float sX = sin(t);
    float cY = cos(t * 0.7);
    float sY = sin(t * 0.7);
    for (int i = 0; i < 40; i++) {
        float phi = float(i) * 0.15707963;
        float r = 0.4 + 0.1 * cos(uKnotQ * phi);
        float x = r * cos(uKnotP * phi);
        float y = r * sin(uKnotP * phi);
        float z = 0.15 * sin(uKnotQ * phi);
        float x1 = x * cY + z * sY;
        float z1 = -x * sY + z * cY;
        float y1 = y * cX - z1 * sX;
        float z2 = y * sX + z1 * cX;
        z2 += 1.8;
        vec2 proj = vec2(x1, y1) / z2;
        float dist = length(uv - proj);
        if (dist < minDist) {
            minDist = dist;
            minZ = z2;
        }
    }
    float tube = smoothstep(uTubeRadius + 0.005, uTubeRadius, minDist);
    float depthAtten = clamp(2.0 - minZ * 0.5, 0.2, 1.0);
    vec3 baseCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.7, 0.1, 1.0), 0.5 + 0.5 * sin(t));
    col += baseCol * tube * depthAtten * (1.2 + audioBoost * 2.0);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
