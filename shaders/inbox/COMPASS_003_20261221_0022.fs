/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float tickGrid = abs(sin(a * uTicks * 0.5));
    float ring1 = smoothstep(0.005, 0.0, abs(r - 0.45)) * (0.5 + 0.5 * tickGrid);
    col += vec3(1.0, 0.85, 0.4) * ring1 * (1.2 + audioBoost * 2.0);
    for (int i = 0; i < 4; i++) {
        float fi = float(i) * 1.5707963;
        float st = t * (float(i) + 1.0) * 0.5;
        mat2 rot = mat2(cos(st), -sin(st), sin(st), cos(st));
        vec2 tuv = rot * uv;
        tuv.y /= (0.3 + uTilt);
        float tr = length(tuv);
        float orbit = smoothstep(0.008, 0.0, abs(tr - (0.3 + float(i) * 0.08)));
        col += vec3(0.1, 0.8, 1.0) * orbit * (0.8 + audioBoost * 1.5);
    }
    float star = 0.0;
    for (int j = 0; j < 4; j++) {
        float fj = float(j) * 1.5707963 + t;
        vec2 dir = vec2(cos(fj), sin(fj));
        float d = dot(normalize(uv), dir);
        if (d > 0.95) star += pow((d - 0.95) * 20.0, 2.0);
    }
    col += vec3(1.0, 1.0, 1.0) * star * (1.0 + audioBoost);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
